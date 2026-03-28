using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Events;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;

namespace AncientsSelectAll;

public static class AncientEventScrollPatch
{
	private sealed class ScrollState
	{
		public ScrollContainer? ScrollContainer;

		public float ViewportHeight;
	}

	private static readonly ConditionalWeakTable<NAncientEventLayout, ScrollState> LayoutStates = new ConditionalWeakTable<NAncientEventLayout, ScrollState>();

	private static readonly FieldInfo OptionsContainerField = AccessTools.Field(typeof(NEventLayout), "_optionsContainer")!;

	private static readonly FieldInfo DialogueField = AccessTools.Field(typeof(NAncientEventLayout), "_dialogue")!;

	private static readonly FieldInfo CurrentDialogueLineField = AccessTools.Field(typeof(NAncientEventLayout), "_currentDialogueLine")!;

	private static readonly FieldInfo ContentField = AccessTools.Field(typeof(NAncientEventLayout), "_content")!;

	private static readonly FieldInfo ContentContainerField = AccessTools.Field(typeof(NAncientEventLayout), "_contentContainer")!;

	private static readonly FieldInfo DialogueContainerField = AccessTools.Field(typeof(NAncientEventLayout), "_dialogueContainer")!;

	private static readonly FieldInfo ContentTweenField = AccessTools.Field(typeof(NAncientEventLayout), "_contentTween")!;

	[HarmonyPatch(typeof(NAncientEventLayout), "OnSetupComplete")]
	private static class AncientEventLayoutSetupPatch
	{
		[HarmonyPrefix]
		private static void Prefix(NAncientEventLayout __instance)
		{
			PrepareScrollableViewport(__instance);
		}
	}

	[HarmonyPatch(typeof(NAncientEventLayout), "SetDialogueLineAndAnimate")]
	private static class AncientEventLayoutContentTweenPatch
	{
		[HarmonyPostfix]
		private static void Postfix(NAncientEventLayout __instance)
		{
			CorrectFinalDialogueTween(__instance);
		}
	}

	private static void PrepareScrollableViewport(NAncientEventLayout layout)
	{
		VBoxContainer optionsContainer = GetOptionsContainer(layout);
		List<Control> optionButtons = optionsContainer.GetChildren().OfType<Control>().ToList();
		if (optionButtons.Count <= 3)
		{
			return;
		}

		foreach (Control optionButton in optionButtons)
		{
			optionButton.ResetSize();
		}
		optionsContainer.ResetSize();

		float viewportHeight = CalculateViewportHeight(optionsContainer, optionButtons);
		if (viewportHeight <= 0f)
		{
			return;
		}

		ScrollState scrollState = LayoutStates.GetValue(layout, static _ => new ScrollState());
		scrollState.ScrollContainer = EnsureScrollContainer(optionsContainer, scrollState.ScrollContainer, viewportHeight, optionButtons);
		scrollState.ViewportHeight = viewportHeight;
		scrollState.ScrollContainer.ScrollVertical = 0;
	}

	private static void CorrectFinalDialogueTween(NAncientEventLayout layout)
	{
		if (!LayoutStates.TryGetValue(layout, out ScrollState? scrollState))
		{
			return;
		}
		if (scrollState.ScrollContainer == null || !scrollState.ScrollContainer.IsValid())
		{
			return;
		}

		VBoxContainer optionsContainer = GetOptionsContainer(layout);
		if (optionsContainer.GetChildCount() <= 3)
		{
			return;
		}

		IList dialogue = (IList)DialogueField.GetValue(layout)!;
		int currentDialogueLine = (int)CurrentDialogueLineField.GetValue(layout)!;
		bool isLastDialogueLine = dialogue.Count == 0 || currentDialogueLine >= dialogue.Count - 1;
		if (!isLastDialogueLine)
		{
			return;
		}

		scrollState.ScrollContainer.ScrollVertical = 0;

		VBoxContainer content = (VBoxContainer)ContentField.GetValue(layout)!;
		Control contentContainer = (Control)ContentContainerField.GetValue(layout)!;
		VBoxContainer dialogueContainer = (VBoxContainer)DialogueContainerField.GetValue(layout)!;

		float targetContentHeight = 0f;
		Control? currentDialogueNode = dialogueContainer.GetChildOrNull<Control>(currentDialogueLine);
		if (currentDialogueNode != null)
		{
			targetContentHeight = currentDialogueNode.Position.Y + currentDialogueNode.Size.Y;
		}
		targetContentHeight += scrollState.ViewportHeight + 10f;

		Tween? existingTween = (Tween?)ContentTweenField.GetValue(layout);
		existingTween?.Kill();

		Tween correctedTween = layout.CreateTween();
		correctedTween.TweenProperty(content, "position", new Vector2(content.Position.X, contentContainer.Size.Y - targetContentHeight), 1.0)
			.SetEase(Tween.EaseType.Out)
			.SetTrans(Tween.TransitionType.Expo);
		correctedTween.Parallel().TweenCallback(Callable.From(delegate
		{
			foreach (NEventOptionButton optionButton in layout.OptionButtons)
			{
				optionButton.FocusMode = Control.FocusModeEnum.All;
			}
			layout.DefaultFocusedControl?.TryGrabFocus();
		})).SetDelay(0.8);

		ContentTweenField.SetValue(layout, correctedTween);
	}

	private static VBoxContainer GetOptionsContainer(NEventLayout layout)
	{
		return (VBoxContainer)OptionsContainerField.GetValue(layout)!;
	}

	private static float CalculateViewportHeight(VBoxContainer optionsContainer, List<Control> optionButtons)
	{
		int visibleCount = System.Math.Min(3, optionButtons.Count);
		if (visibleCount == 0)
		{
			return 0f;
		}

		float height = 0f;
		for (int i = 0; i < visibleCount; i++)
		{
			Control optionButton = optionButtons[i];
			float optionHeight = optionButton.Size.Y;
			if (optionHeight <= 0f)
			{
				optionHeight = optionButton.GetCombinedMinimumSize().Y;
			}
			height += optionHeight;
		}

		int separation = optionsContainer.GetThemeConstant("separation", "VBoxContainer");
		height += separation * (visibleCount - 1);
		return height;
	}

	private static ScrollContainer EnsureScrollContainer(VBoxContainer optionsContainer, ScrollContainer? existingScroll, float viewportHeight, List<Control> optionButtons)
	{
		ScrollContainer scrollContainer = existingScroll != null && existingScroll.IsValid()
			? existingScroll
			: new ScrollContainer();

		if (optionsContainer.GetParent() != scrollContainer)
		{
			Control? originalParent = optionsContainer.GetParent<Control>();
			if (originalParent == null)
			{
				return scrollContainer;
			}

			int originalIndex = optionsContainer.GetIndex();
			CopyLayout(optionsContainer, scrollContainer);
			scrollContainer.Name = "AncientRelicOptionsScroll";

			originalParent.RemoveChild(optionsContainer);
			originalParent.AddChild(scrollContainer);
			originalParent.MoveChild(scrollContainer, originalIndex);
			scrollContainer.AddChild(optionsContainer);
		}

		scrollContainer.HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled;
		scrollContainer.VerticalScrollMode = ScrollContainer.ScrollMode.Auto;
		scrollContainer.FollowFocus = true;
		scrollContainer.DrawFocusBorder = false;
		scrollContainer.MouseFilter = Control.MouseFilterEnum.Stop;
		scrollContainer.CustomMinimumSize = new Vector2(scrollContainer.CustomMinimumSize.X, viewportHeight);
		scrollContainer.Size = new Vector2(scrollContainer.Size.X, viewportHeight);
		scrollContainer.ScrollVerticalCustomStep = optionButtons.Count > 0
			? System.Math.Max(optionButtons[0].Size.Y, optionButtons[0].GetCombinedMinimumSize().Y)
			: 0f;
		return scrollContainer;
	}

	private static void CopyLayout(Control source, Control target)
	{
		target.AnchorLeft = source.AnchorLeft;
		target.AnchorTop = source.AnchorTop;
		target.AnchorRight = source.AnchorRight;
		target.AnchorBottom = source.AnchorBottom;
		target.OffsetLeft = source.OffsetLeft;
		target.OffsetTop = source.OffsetTop;
		target.OffsetRight = source.OffsetRight;
		target.OffsetBottom = source.OffsetBottom;
		target.GrowHorizontal = source.GrowHorizontal;
		target.GrowVertical = source.GrowVertical;
		target.SizeFlagsHorizontal = source.SizeFlagsHorizontal;
		target.SizeFlagsVertical = source.SizeFlagsVertical;
		target.SizeFlagsStretchRatio = source.SizeFlagsStretchRatio;
		target.Theme = source.Theme;
		target.ThemeTypeVariation = source.ThemeTypeVariation;
		target.CustomMinimumSize = source.CustomMinimumSize;
	}
}
