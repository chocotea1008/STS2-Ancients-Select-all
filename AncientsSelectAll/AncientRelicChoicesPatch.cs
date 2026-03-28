using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Models.Relics;

namespace AncientsSelectAll;

[HarmonyPatch(typeof(AncientEventModel), "GenerateInitialOptionsWrapper")]
public static class AncientRelicChoicesPatch
{
	private static readonly FieldInfo GeneratedOptionsField = AccessTools.Field(typeof(AncientEventModel), "_generatedOptions")!;

	[HarmonyPostfix]
	private static void Postfix(AncientEventModel __instance, ref IReadOnlyList<EventOption> __result)
	{
		AncientsSelectAllConfig config = AncientsSelectAllConfig.Load();
		if (!config.IsEnabled(__instance))
		{
			return;
		}

		if (ShouldKeepOriginalResult(__result))
		{
			return;
		}

		List<EventOption>? expandedOptions = BuildExpandedOptions(__instance);
		if (expandedOptions == null || expandedOptions.Count <= __result.Count)
		{
			return;
		}

		__result = expandedOptions;
		GeneratedOptionsField.SetValue(__instance, expandedOptions);
	}

	private static bool ShouldKeepOriginalResult(IReadOnlyList<EventOption> options)
	{
		return options.Count == 0 || options.Any((EventOption option) => option.IsProceed);
	}

	private static List<EventOption>? BuildExpandedOptions(AncientEventModel ancient)
	{
		if (ancient.Owner == null)
		{
			return null;
		}

		return ancient switch
		{
			Pael => BuildPaelOptions(ancient),
			Tanx => BuildTanxOptions(ancient),
			Vakuu => AllRelicOptions(ancient),
			Darv => BuildDarvOptions(ancient),
			Neow => BuildNeowOptions(ancient),
			Orobas => BuildOrobasOptions(ancient),
			Tezcatara => AllRelicOptions(ancient),
			Nonupeipe => BuildNonupeipeOptions(ancient),
			_ => BuildGenericAncientOptions(ancient),
		};
	}

	private static List<EventOption> BuildPaelOptions(AncientEventModel ancient)
	{
		bool canOfferClaw = ancient.Owner!.Deck.Cards.Count((CardModel card) => ModelDb.Enchantment<Goopy>().CanEnchant(card)) >= 3;
		bool canOfferTooth = ancient.Owner.Deck.Cards.Count((CardModel card) => card.IsRemovable) >= 5;
		bool canOfferLegion = !ancient.Owner.HasEventPet();

		return FilterRelicOptions(ancient, (EventOption option) => option.Relic switch
		{
			PaelsClaw => canOfferClaw,
			PaelsTooth => canOfferTooth,
			PaelsLegion => canOfferLegion,
			_ => true,
		});
	}

	private static List<EventOption> BuildTanxOptions(AncientEventModel ancient)
	{
		bool canOfferApex = ancient.Owner!.Deck.Cards.Count((CardModel card) => ModelDb.Enchantment<Instinct>().CanEnchant(card)) >= 3;
		return FilterRelicOptions(ancient, (EventOption option) => option.Relic is not TriBoomerang || canOfferApex);
	}

	private static List<EventOption> BuildDarvOptions(AncientEventModel ancient)
	{
		bool deckGetsCleared = ancient.Owner!.RunState.Modifiers.Any((ModifierModel modifier) => modifier.ClearsPlayerDeck);
		int currentActIndex = ancient.Owner.RunState.CurrentActIndex;

		return FilterRelicOptions(ancient, (EventOption option) => option.Relic switch
		{
			PandorasBox => !deckGetsCleared,
			Ectoplasm => currentActIndex == 1,
			Sozu => currentActIndex == 1,
			PhilosophersStone => currentActIndex == 2,
			VelvetChoker => currentActIndex == 2,
			_ => true,
		});
	}

	private static List<EventOption>? BuildNeowOptions(AncientEventModel ancient)
	{
		if (ancient.Owner!.RunState.Modifiers.Count > 0)
		{
			return null;
		}

		bool isSinglePlayer = ancient.Owner.RunState.Players.Count == 1;
		bool canOfferBundles = ScrollBoxes.CanGenerateBundles(ancient.Owner);

		return FilterRelicOptions(ancient, (EventOption option) => option.Relic switch
		{
			ScrollBoxes => canOfferBundles,
			MassiveScroll => !isSinglePlayer,
			SilverCrucible => isSinglePlayer,
			_ => true,
		});
	}

	private static List<EventOption> BuildOrobasOptions(AncientEventModel ancient)
	{
		ModelId currentCharacterId = ancient.Owner!.Character.Id;
		HashSet<ModelId> alternateUnlockedCharacters = ancient.Owner.UnlockState.Characters
			.Where((CharacterModel character) => character.Id != currentCharacterId)
			.Select((CharacterModel character) => character.Id)
			.ToHashSet();
		bool hasAlternateUnlocks = alternateUnlockedCharacters.Count > 0;

		return FilterRelicOptions(ancient, (EventOption option) => option.Relic switch
		{
			SeaGlass seaGlass when seaGlass.CharacterId == null => false,
			SeaGlass seaGlass => hasAlternateUnlocks
				? alternateUnlockedCharacters.Contains(seaGlass.CharacterId!)
				: seaGlass.CharacterId == currentCharacterId,
			_ => true,
		});
	}

	private static List<EventOption> BuildNonupeipeOptions(AncientEventModel ancient)
	{
		bool canOfferBracelet = ancient.Owner!.Deck.Cards.Count((CardModel card) => ModelDb.Enchantment<Swift>().CanEnchant(card)) >= 4;
		return FilterRelicOptions(ancient, (EventOption option) => option.Relic is not BeautifulBracelet || canOfferBracelet);
	}

	private static List<EventOption> AllRelicOptions(AncientEventModel ancient)
	{
		return FilterRelicOptions(ancient, static (EventOption _) => true);
	}

	private static List<EventOption> BuildGenericAncientOptions(AncientEventModel ancient)
	{
		return ancient.AllPossibleOptions
			.Where((EventOption option) => option.Relic != null)
			.Where((EventOption option) => !option.IsLocked)
			.ToList();
	}

	private static List<EventOption> FilterRelicOptions(AncientEventModel ancient, System.Func<EventOption, bool> predicate)
	{
		return ancient.AllPossibleOptions
			.Where((EventOption option) => option.Relic != null)
			.Where(predicate)
			.ToList();
	}
}
