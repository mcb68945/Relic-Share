using HarmonyLib;
using MegaCrit.Sts2.Core.Multiplayer.Game;

namespace RelicShare.V111;

[HarmonyPatch(typeof(TreasureRoomRelicSynchronizer), "OnPicked")]
internal static class TreasureRoomRelicSynchronizer_OnPicked_TryComplete_Patch
{
	internal static void Postfix(TreasureRoomRelicSynchronizer __instance)
	{
		TreasureRoomRelicSynchronizer_AwardRelics_Patch.TryCompleteRoundIfReady(__instance);
	}
}
