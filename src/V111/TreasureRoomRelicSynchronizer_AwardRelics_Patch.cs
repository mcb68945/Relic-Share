using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.TreasureRelicPicking;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Runs;

namespace RelicShare.V111;

[HarmonyPatch(typeof(TreasureRoomRelicSynchronizer), "AwardRelics")]
internal static class TreasureRoomRelicSynchronizer_AwardRelics_Patch
{
	private sealed class PendingRound
	{
		public required List<RelicPickingResult> Results;

		public required List<Player> NeedyPlayers;

		public required List<RelicModel> OriginalRelics;

		public required HashSet<int> ClaimedIndices;
	}

	private static readonly FieldInfo PlayerCollectionField = AccessTools.Field(typeof(TreasureRoomRelicSynchronizer), "_playerCollection");

	private static readonly FieldInfo VotesField = AccessTools.Field(typeof(TreasureRoomRelicSynchronizer), "_votes");

	private static readonly FieldInfo CurrentRelicsField = AccessTools.Field(typeof(TreasureRoomRelicSynchronizer), "_currentRelics");

	private static readonly FieldInfo RngField = AccessTools.Field(typeof(TreasureRoomRelicSynchronizer), "_rng");

	private static readonly FieldInfo RelicsAwardedField = AccessTools.Field(typeof(TreasureRoomRelicSynchronizer), "RelicsAwarded");

	private static readonly FieldInfo VotesChangedField = AccessTools.Field(typeof(TreasureRoomRelicSynchronizer), "VotesChanged");

	private static readonly MethodInfo EndRelicVotingMethod = AccessTools.Method(typeof(TreasureRoomRelicSynchronizer), "EndRelicVoting");

	private static readonly ConditionalWeakTable<TreasureRoomRelicSynchronizer, PendingRound> Pending = new ConditionalWeakTable<TreasureRoomRelicSynchronizer, PendingRound>();

	internal static bool HasPendingRound(TreasureRoomRelicSynchronizer instance)
	{
		PendingRound value;
		return Pending.TryGetValue(instance, out value);
	}

	internal static bool TryGetOriginalRelics(TreasureRoomRelicSynchronizer instance, out List<RelicModel> originalRelics)
	{
		if (Pending.TryGetValue(instance, out PendingRound value))
		{
			originalRelics = value.OriginalRelics;
			return true;
		}
		originalRelics = null;
		return false;
	}

	internal static bool TryGetClaimedIndices(TreasureRoomRelicSynchronizer instance, out HashSet<int> claimedIndices)
	{
		if (Pending.TryGetValue(instance, out PendingRound value))
		{
			claimedIndices = value.ClaimedIndices;
			return true;
		}
		claimedIndices = null;
		return false;
	}

	internal static bool TryGetNeedyPlayers(TreasureRoomRelicSynchronizer instance, out List<Player> needyPlayers)
	{
		if (Pending.TryGetValue(instance, out PendingRound value))
		{
			needyPlayers = value.NeedyPlayers;
			return true;
		}
		needyPlayers = null;
		return false;
	}

	internal static bool Prefix(TreasureRoomRelicSynchronizer __instance)
	{
		try
		{
			IPlayerCollection playerCollection = (IPlayerCollection)PlayerCollectionField.GetValue(__instance);
			List<TreasureRoomRelicSynchronizer.PlayerVote> votes = (List<TreasureRoomRelicSynchronizer.PlayerVote>)VotesField.GetValue(__instance);
			if (Pending.TryGetValue(__instance, out PendingRound value))
			{
				ResolveRound(__instance, playerCollection, votes, value.NeedyPlayers, value.OriginalRelics, value.Results, value.ClaimedIndices, invokeEndRelicVotingIfFinished: false);
				return false;
			}
			List<RelicModel> list = (List<RelicModel>)CurrentRelicsField.GetValue(__instance);
			IReadOnlyList<Player> players = playerCollection.Players;
			if (!NeedsATieBreakChoice(playerCollection, votes, players, list))
			{
				return true;
			}
			ResolveRound(__instance, playerCollection, votes, players, list, new List<RelicPickingResult>(), new HashSet<int>(), invokeEndRelicVotingIfFinished: false);
			return false;
		}
		catch (Exception value2)
		{
			Log.Error($"[RelicShare] Tie re-pick patch failed, falling back to native relic awarding: {value2}", 0);
			Pending.Remove(__instance);
			return true;
		}
	}

	private static bool NeedsATieBreakChoice(IPlayerCollection playerCollection, List<TreasureRoomRelicSynchronizer.PlayerVote> votes, IReadOnlyList<Player> players, List<RelicModel> currentRelics)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (Player player in players)
		{
			TreasureRoomRelicSynchronizer.PlayerVote playerVote = votes[playerCollection.GetPlayerSlotIndex(player)];
			if (playerVote.index.HasValue)
			{
				hashSet.Add(playerVote.index.Value);
			}
		}
		int num = currentRelics.Count - hashSet.Count;
		int num2 = players.Count - hashSet.Count;
		if (num > 1)
		{
			return num2 > 0;
		}
		return false;
	}

	private static void ResolveRound(TreasureRoomRelicSynchronizer instance, IPlayerCollection playerCollection, List<TreasureRoomRelicSynchronizer.PlayerVote> votes, IReadOnlyList<Player> players, List<RelicModel> relics, List<RelicPickingResult> priorResults, HashSet<int> priorClaimedIndices, bool invokeEndRelicVotingIfFinished)
	{
		TreasureRoomRelicSynchronizer instance2 = instance;
		IPlayerCollection playerCollection2 = playerCollection;
		List<TreasureRoomRelicSynchronizer.PlayerVote> votes2 = votes;
		List<RelicModel> relics2 = relics;
		Rng rng = (Rng)RngField.GetValue(instance2);
		Dictionary<int, List<Player>> dictionary = new Dictionary<int, List<Player>>();
		foreach (Player player in players)
		{
			TreasureRoomRelicSynchronizer.PlayerVote playerVote = votes2[playerCollection2.GetPlayerSlotIndex(player)];
			if (playerVote.index.HasValue)
			{
				if (!dictionary.TryGetValue(playerVote.index.Value, out var value))
				{
					value = new List<Player>();
					dictionary[playerVote.index.Value] = value;
				}
				value.Add(player);
			}
		}
		List<RelicPickingResult> results = new List<RelicPickingResult>(priorResults);
		HashSet<int> claimedIndices = new HashSet<int>(priorClaimedIndices);
		List<RelicPickingResult> list = new List<RelicPickingResult>();
		foreach (var (num2, list3) in dictionary)
		{
			if (!claimedIndices.Contains(num2))
			{
				RelicModel relicModel = relics2[num2];
				RelicPickingResult item = ((list3.Count != 1) ? V111Compat.GenerateRelicFight(list3, relicModel, (Func<RelicPickingFightMove>)(() => rng.NextItem(Enum.GetValues<RelicPickingFightMove>()))) : V111Compat.NewResult(RelicPickingResultType.OnlyOnePlayerVoted, relicModel, list3[0]));
				results.Add(item);
				list.Add(item);
				claimedIndices.Add(num2);
			}
		}
		List<Player> needyPlayers = players.Where((Player p) => !results.Any((RelicPickingResult r) => r.player == p)).ToList();
		bool flag = needyPlayers.Count == 0;
		if (list.Count > 0 && RelicsAwardedField.GetValue(instance2) is Action<List<RelicPickingResult>> action)
		{
			if (!flag)
			{
				Pending.AddOrUpdate(instance2, new PendingRound
				{
					Results = results,
					NeedyPlayers = needyPlayers,
					OriginalRelics = relics2,
					ClaimedIndices = claimedIndices
				});
				NTreasureRoomRelicCollection_SuppressCompletionSignals_Patch.SuppressPickingComplete = true;
				NTreasureRoomRelicCollection_SuppressCompletionSignals_Patch.OnSuppressedPickingComplete = delegate
				{
					NTreasureRoomRelicCollection_SuppressCompletionSignals_Patch.OnSuppressedPickingComplete = null;
					UnlockNeedyPlayers(instance2, playerCollection2, votes2, needyPlayers, relics2, claimedIndices);
				};
				action(list);
				return;
			}
			NTreasureRoomRelicCollection_SuppressCompletionSignals_Patch.SuppressPickingComplete = false;
			action(list);
		}
		if (flag)
		{
			Pending.Remove(instance2);
			Log.Info($"[RelicShare] Tie re-pick finished - {results.Count - priorResults.Count} pick(s) resolved this round, {results.Count} relic(s) awarded in total.", 0);
			if (invokeEndRelicVotingIfFinished)
			{
				EndRelicVotingMethod.Invoke(instance2, null);
			}
		}
		else
		{
			Pending.AddOrUpdate(instance2, new PendingRound
			{
				Results = results,
				NeedyPlayers = needyPlayers,
				OriginalRelics = relics2,
				ClaimedIndices = claimedIndices
			});
			UnlockNeedyPlayers(instance2, playerCollection2, votes2, needyPlayers, relics2, claimedIndices);
		}
	}

	private static void UnlockNeedyPlayers(TreasureRoomRelicSynchronizer instance, IPlayerCollection playerCollection, List<TreasureRoomRelicSynchronizer.PlayerVote> votes, List<Player> needyPlayers, List<RelicModel> relics, HashSet<int> claimedIndices)
	{
		TreasureRoomRelicSynchronizer instance2 = instance;
		foreach (Player needyPlayer in needyPlayers)
		{
			TreasureRoomRelicSynchronizer.PlayerVote playerVote = votes[playerCollection.GetPlayerSlotIndex(needyPlayer)];
			playerVote.index = null;
			playerVote.voteReceived = false;
		}
		Log.Info($"[RelicShare] Tie on a relic - {needyPlayers.Count} player(s) choosing between {relics.Count - claimedIndices.Count} leftover relic(s) instead of getting one auto-assigned.", 0);
		NTreasureRoomRelicCollection_SuppressCompletionSignals_Patch.Current?.SetSelectionEnabled(isEnabled: true);
		HashSet<ulong> needyIds = new HashSet<ulong>(needyPlayers.Select((Player p) => p.NetId));
		Hands.LocalRepicking = delegate
		{
			ulong? netId = LocalContext.NetId;
			if (netId.HasValue)
			{
				ulong valueOrDefault = netId.GetValueOrDefault();
				if (needyIds.Contains(valueOrDefault))
				{
					return HasPendingRound(instance2);
				}
			}
			return false;
		};
		Hands.ResetForRepick(NTreasureRoomRelicCollection_SuppressCompletionSignals_Patch.Current, needyIds.Contains);
		if (VotesChangedField.GetValue(instance2) is Action action)
		{
			action();
		}
	}

	internal static void TryCompleteRoundIfReady(TreasureRoomRelicSynchronizer instance)
	{
		try
		{
			if (Pending.TryGetValue(instance, out PendingRound value))
			{
				IPlayerCollection playerCollection = (IPlayerCollection)PlayerCollectionField.GetValue(instance);
				List<TreasureRoomRelicSynchronizer.PlayerVote> votes = (List<TreasureRoomRelicSynchronizer.PlayerVote>)VotesField.GetValue(instance);
				if (value.NeedyPlayers.All((Player p) => votes[playerCollection.GetPlayerSlotIndex(p)].voteReceived))
				{
					Log.Warn($"[RelicShare] Resolving a tie re-pick manually - native \"has everyone voted\" never re-fired on its own even though all {value.NeedyPlayers.Count} needy player(s) had voted.", 0);
					ResolveRound(instance, playerCollection, votes, value.NeedyPlayers, value.OriginalRelics, value.Results, value.ClaimedIndices, invokeEndRelicVotingIfFinished: true);
				}
			}
		}
		catch (Exception value2)
		{
			Log.Error($"[RelicShare] Manual tie re-pick completion check failed: {value2}", 0);
		}
	}
}
