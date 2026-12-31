using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.TreasureRelicPicking;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Random;

namespace RelicShare.V113;

[HarmonyPatch(typeof(TreasureRoomRelicSynchronizer), "AwardRelics")]
internal static class AwardRelics_Patch
{
	internal static bool Prefix(TreasureRoomRelicSynchronizer __instance)
	{
		try
		{
			if (!Chest.Applies(__instance))
			{
				return true;
			}
			IReadOnlyList<Player> players = Sync.RunState(__instance).Players;
			List<RelicModel> list = Sync.CurrentRelics(__instance);
			List<TreasureRoomRelicSynchronizer.PlayerVote> list2 = Sync.Votes(__instance);
			if (list == null || list2.Count != players.Count)
			{
				return true;
			}
			SortedDictionary<int, List<Player>> sortedDictionary = new SortedDictionary<int, List<Player>>();
			for (int j = 0; j < players.Count; j++)
			{
				if (Chest.Resolved.Contains(players[j].NetId))
				{
					continue;
				}
				int? index = list2[j].index;
				if (!index.HasValue)
				{
					continue;
				}
				int valueOrDefault = index.GetValueOrDefault();
				if (valueOrDefault >= 0 && valueOrDefault < list.Count)
				{
					if (!sortedDictionary.TryGetValue(valueOrDefault, out var value))
					{
						value = (sortedDictionary[valueOrDefault] = new List<Player>());
					}
					value.Add(players[j]);
				}
			}
			int num = sortedDictionary.Values.Sum((List<Player> g) => g.Count - 1);
			int num2 = list.Count - sortedDictionary.Count;
			if (num == 0 || num2 <= num)
			{
				Chest.RepickOpen = false;
				if (Chest.RepickRounds > 0)
				{
					Log.Info($"[RelicShare] Tie re-pick finished after {Chest.RepickRounds} extra round(s).", 0);
				}
				return true;
			}
			Rng rng = Sync.Rng(__instance);
			RelicPickingFightMove[] moves = Enum.GetValues<RelicPickingFightMove>();
			List<RelicPickingResult> list4 = new List<RelicPickingResult>();
			foreach (KeyValuePair<int, List<Player>> item2 in sortedDictionary)
			{
				item2.Deconstruct(out var key, out var value2);
				int num3 = key;
				List<Player> list5 = value2;
				RelicPickingResult item = ((list5.Count == 1) ? new RelicPickingResult
				{
					type = RelicPickingResultType.OnlyOnePlayerVoted,
					relic = list[num3],
					relicIndex = num3,
					player = list5[0]
				} : RelicPickingResult.GenerateRelicFight(list5, list[num3], num3, () => rng.NextItem(moves)));
				list4.Add(item);
			}
			foreach (RelicPickingResult item3 in list4)
			{
				Chest.Resolved.Add(item3.player.NetId);
				Chest.ResolvedWithRelic.Add(item3.player.NetId);
			}
			for (int k = 0; k < players.Count; k++)
			{
				if (list2[k].voteReceived && !list2[k].index.HasValue)
				{
					Chest.Resolved.Add(players[k].NetId);
				}
			}
			foreach (int item4 in from r in list4
				select r.relicIndex into i
				orderby i descending
				select i)
			{
				list.RemoveAt(item4);
			}
			Sync.SetRoundsLeft(__instance, 2);
			Sync.FireRelicsAwarded(__instance, list4, isFinished: false);
			int num4 = 0;
			for (int l = 0; l < players.Count; l++)
			{
				bool flag = Chest.Resolved.Contains(players[l].NetId);
				list2[l].index = null;
				list2[l].voteReceived = flag;
				if (!flag)
				{
					num4++;
				}
			}
			Sync.FireVotesChanged(__instance);
			Chest.RepickRounds++;
			Chest.RepickOpen = true;
			Log.Info($"[RelicShare] Tie on a relic - {num4} player(s) choosing again between {list.Count} leftover relic(s) instead of getting one auto-assigned.", 0);
			return false;
		}
		catch (Exception value3)
		{
			Log.Error($"[RelicShare] Tie re-pick failed, falling back to the game's own relic awarding: {value3}", 0);
			return true;
		}
	}
}
