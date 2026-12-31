using System;
using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Multiplayer.Game;

namespace RelicShare.V114;

[HarmonyPatch(typeof(TreasureRoomRelicSynchronizer), "VoteForDummyPlayers")]
internal static class VoteForDummyPlayers_Patch
{
	internal static void Postfix(TreasureRoomRelicSynchronizer __instance)
	{
		try
		{
			if (!Chest.Applies(__instance))
			{
				return;
			}
			if (Chest.ClearAtNextRound)
			{
				Chest.ClearAtNextRound = false;
				Chest.Resolved.Clear();
				Chest.ResolvedWithRelic.Clear();
			}
			else
			{
				if (!Chest.RepickOpen)
				{
					return;
				}
				IReadOnlyList<Player> players = Sync.RunState(__instance).Players;
				List<TreasureRoomRelicSynchronizer.PlayerVote> list = Sync.Votes(__instance);
				for (int i = 0; i < players.Count && i < list.Count; i++)
				{
					if (Chest.Resolved.Contains(players[i].NetId))
					{
						list[i].index = null;
						list[i].voteReceived = true;
					}
				}
				Sync.FireVotesChanged(__instance);
			}
		}
		catch (Exception value)
		{
			Log.Error($"[RelicShare] Re-pick vote setup failed: {value}", 0);
		}
	}
}
