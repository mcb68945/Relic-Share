using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Screens.TreasureRoomRelic;

namespace RelicShare.V114;

[HarmonyPatch(typeof(NTreasureRoomRelicCollection), "RefreshNavigation")]
internal static class RefreshNavigation_Patch
{
	internal static void Postfix(NTreasureRoomRelicCollection __instance)
	{
		if (!Chest.RepickOpen)
		{
			return;
		}
		try
		{
			Hands.ResetForRepick(__instance, (ulong id) => !Chest.Resolved.Contains(id));
		}
		catch (Exception value)
		{
			Log.Error($"[RelicShare] Hand reset failed: {value}", 0);
		}
	}
}
