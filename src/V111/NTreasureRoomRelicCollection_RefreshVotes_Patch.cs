using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Nodes.Screens.TreasureRoomRelic;
using MegaCrit.Sts2.Core.Runs;

namespace RelicShare.V111;

[HarmonyPatch(typeof(NTreasureRoomRelicCollection), "RefreshVotes")]
internal static class NTreasureRoomRelicCollection_RefreshVotes_Patch
{
	private static readonly FieldInfo HoldersInUseField = AccessTools.Field(typeof(NTreasureRoomRelicCollection), "_holdersInUse");

	internal static void Postfix(NTreasureRoomRelicCollection __instance)
	{
		try
		{
			TreasureRoomRelicSynchronizer treasureRoomRelicSynchronizer = RunManager.Instance?.TreasureRoomRelicSynchronizer;
			if (treasureRoomRelicSynchronizer == null || !TreasureRoomRelicSynchronizer_AwardRelics_Patch.TryGetClaimedIndices(treasureRoomRelicSynchronizer, out HashSet<int> claimedIndices) || !(HoldersInUseField.GetValue(__instance) is IEnumerable enumerable))
			{
				return;
			}
			foreach (object item in enumerable)
			{
				if (item is NTreasureRoomRelicHolder nTreasureRoomRelicHolder && claimedIndices.Contains(nTreasureRoomRelicHolder.Index))
				{
					nTreasureRoomRelicHolder.Visible = false;
				}
			}
		}
		catch (Exception value)
		{
			Log.Error($"[RelicShare] Failed to hide already-claimed relic(s) during a tie re-pick: {value}", 0);
		}
	}
}
