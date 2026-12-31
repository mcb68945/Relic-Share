using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.TreasureRelicPicking;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Runs;

namespace RelicShare.V113;

internal static class Sync
{
	private static readonly AccessTools.FieldRef<TreasureRoomRelicSynchronizer, IRunState> RunStateRef = AccessTools.FieldRefAccess<TreasureRoomRelicSynchronizer, IRunState>("_runState");

	private static readonly AccessTools.FieldRef<TreasureRoomRelicSynchronizer, List<RelicModel>?> CurrentRelicsRef = AccessTools.FieldRefAccess<TreasureRoomRelicSynchronizer, List<RelicModel>>("_currentRelics");

	private static readonly AccessTools.FieldRef<TreasureRoomRelicSynchronizer, List<TreasureRoomRelicSynchronizer.PlayerVote>> VotesRef = AccessTools.FieldRefAccess<TreasureRoomRelicSynchronizer, List<TreasureRoomRelicSynchronizer.PlayerVote>>("_votes");

	private static readonly AccessTools.FieldRef<TreasureRoomRelicSynchronizer, Rng> RngRef = AccessTools.FieldRefAccess<TreasureRoomRelicSynchronizer, Rng>("_rng");

	private static readonly AccessTools.FieldRef<TreasureRoomRelicSynchronizer, RelicGrabBag> GrabBagRef = AccessTools.FieldRefAccess<TreasureRoomRelicSynchronizer, RelicGrabBag>("_sharedGrabBag");

	private static readonly AccessTools.FieldRef<TreasureRoomRelicSynchronizer, int> RoundsLeftRef = AccessTools.FieldRefAccess<TreasureRoomRelicSynchronizer, int>("_roundsLeft");

	private static readonly AccessTools.FieldRef<TreasureRoomRelicSynchronizer, Action?> VotesChangedRef = AccessTools.FieldRefAccess<TreasureRoomRelicSynchronizer, Action>("VotesChanged");

	private static readonly AccessTools.FieldRef<TreasureRoomRelicSynchronizer, Action<List<RelicPickingResult>, bool>?> RelicsAwardedRef = AccessTools.FieldRefAccess<TreasureRoomRelicSynchronizer, Action<List<RelicPickingResult>, bool>>("RelicsAwarded");

	private static readonly MethodInfo LocalPlayerGetter = AccessTools.PropertyGetter(typeof(TreasureRoomRelicSynchronizer), "LocalPlayer");

	internal static IRunState RunState(TreasureRoomRelicSynchronizer s)
	{
		return RunStateRef(s);
	}

	internal static List<RelicModel>? CurrentRelics(TreasureRoomRelicSynchronizer s)
	{
		return CurrentRelicsRef(s);
	}

	internal static List<TreasureRoomRelicSynchronizer.PlayerVote> Votes(TreasureRoomRelicSynchronizer s)
	{
		return VotesRef(s);
	}

	internal static Rng Rng(TreasureRoomRelicSynchronizer s)
	{
		return RngRef(s);
	}

	internal static RelicGrabBag GrabBag(TreasureRoomRelicSynchronizer s)
	{
		return GrabBagRef(s);
	}

	internal static void SetRoundsLeft(TreasureRoomRelicSynchronizer s, int n)
	{
		RoundsLeftRef(s) = n;
	}

	internal static Player? LocalPlayer(TreasureRoomRelicSynchronizer s)
	{
		return LocalPlayerGetter.Invoke(s, null) as Player;
	}

	internal static void FireVotesChanged(TreasureRoomRelicSynchronizer s)
	{
		VotesChangedRef(s)?.Invoke();
	}

	internal static void FireRelicsAwarded(TreasureRoomRelicSynchronizer s, List<RelicPickingResult> results, bool isFinished)
	{
		RelicsAwardedRef(s)?.Invoke(results, isFinished);
	}
}
