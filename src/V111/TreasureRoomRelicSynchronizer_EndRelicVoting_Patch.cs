using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Multiplayer.Game;

namespace RelicShare.V111;

[HarmonyPatch(typeof(TreasureRoomRelicSynchronizer), "EndRelicVoting")]
internal static class TreasureRoomRelicSynchronizer_EndRelicVoting_Patch
{
	internal static bool Prefix(TreasureRoomRelicSynchronizer __instance)
	{
		try
		{
			return !TreasureRoomRelicSynchronizer_AwardRelics_Patch.HasPendingRound(__instance);
		}
		catch (Exception value)
		{
			Log.Error($"[RelicShare] Pending-round check before EndRelicVoting failed, letting native behavior proceed: {value}", 0);
			return true;
		}
	}
}
