using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;

namespace AncientsSelectAll;

[ModInitializer("OnModLoaded")]
public static class AncientsSelectAllMod
{
	public static void OnModLoaded()
	{
		AncientsSelectAllConfig.EnsureExists();
		new Harmony("codex.ancients_select_all").PatchAll();
		Log.Info("Ancients-Select-all mod loaded.");
	}
}
