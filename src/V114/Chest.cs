using System.Collections.Generic;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Runs;

namespace RelicShare.V114;

internal static class Chest
{
	private static TreasureRoomRelicSynchronizer? _sync;

	internal static readonly HashSet<ulong> Resolved = new HashSet<ulong>();

	internal static readonly HashSet<ulong> ResolvedWithRelic = new HashSet<ulong>();

	internal static int RepickRounds;

	internal static bool RepickOpen;

	internal static bool ClearAtNextRound;

	internal static void Begin(TreasureRoomRelicSynchronizer sync)
	{
		_sync = sync;
		Resolved.Clear();
		ResolvedWithRelic.Clear();
		RepickRounds = 0;
		RepickOpen = false;
		ClearAtNextRound = false;
		Hands.LocalRepicking = delegate
		{
			if (RepickOpen)
			{
				ulong? netId = LocalContext.NetId;
				if (netId.HasValue)
				{
					ulong valueOrDefault = netId.GetValueOrDefault();
					return !Resolved.Contains(valueOrDefault);
				}
			}
			return false;
		};
	}

	internal static bool Applies(TreasureRoomRelicSynchronizer sync)
	{
		if (sync != _sync)
		{
			return false;
		}
		RunManager instance = RunManager.Instance;
		if (instance == null || instance.IsSingleplayerOrFakeMultiplayer)
		{
			return false;
		}
		return Sync.RunState(sync).Players.Count > 1;
	}
}
