using System;
using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Screens.TreasureRoomRelic;

namespace RelicShare.V113;

[HarmonyPatch(typeof(NTreasureRoomRelicCollection), "RefreshNavigation")]
internal static class RefreshNavigation_Patch
{
	private static readonly AccessTools.FieldRef<NTreasureRoomRelicCollection, List<NTreasureRoomRelicHolder>> HoldersRef = AccessTools.FieldRefAccess<NTreasureRoomRelicCollection, List<NTreasureRoomRelicHolder>>("_holdersInUse");

	internal static void Prefix(NTreasureRoomRelicCollection __instance)
	{
		try
		{
			HolderRemoval.Apply(HoldersRef(__instance));
		}
		catch (Exception value)
		{
			Log.Error($"[RelicShare] Holder cleanup failed: {value}", 0);
		}
		if (Chest.RepickRounds > 0)
		{
			Hands.ResetForRepick(__instance, (ulong id) => !Chest.Resolved.Contains(id));
		}
	}
}
