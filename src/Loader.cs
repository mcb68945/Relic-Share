using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;

namespace RelicShare;

/// <summary>
/// The only [ModInitializer]. Every game-version build is compiled into this one DLL, each in its own namespace
/// (RelicShare.V111 / V113 / V114), so nothing is loaded at runtime. The loader looks at the game's chest code by
/// reflection and starts the matching build; the other builds' code is never run, so the game never resolves their
/// references to members that don't exist in this version.
/// </summary>
[ModInitializer("ModLoaded")]
public static class Loader
{
	public static void ModLoaded()
	{
		try
		{
			Type? type = AccessTools.TypeByName("MegaCrit.Sts2.Core.Multiplayer.Game.TreasureRoomRelicSynchronizer");
			bool v114 = type != null && AccessTools.Field(type, "_currentRound") != null;
			bool v113 = type != null && AccessTools.Field(type, "_roundsLeft") != null;
			string build = v114 ? "V114" : (v113 ? "V113" : "V111");
			Log.Info($"[RelicShare] Game chest code is {(v114 ? "round-numbered (v0.114+)" : (v113 ? "multi-round (v0.113)" : "single-round (v0.111)"))} - starting the {build} build.", 0);
			switch (build)
			{
			case "V114":
				Start114();
				break;
			case "V113":
				Start113();
				break;
			default:
				Start111();
				break;
			}
		}
		catch (Exception value)
		{
			Log.Error($"[RelicShare] Loader failed - mod not loaded: {value}", 0);
		}
	}

	// Separate methods so the JIT only touches the chosen build's types.
	private static void Start111() => RelicShare.V111.RelicShareMod.ModLoaded();

	private static void Start113() => RelicShare.V113.RelicShareMod.ModLoaded();

	private static void Start114() => RelicShare.V114.RelicShareMod.ModLoaded();
}
