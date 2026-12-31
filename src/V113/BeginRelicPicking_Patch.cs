using System;
using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Runs;

namespace RelicShare.V113;

[HarmonyPatch(typeof(TreasureRoomRelicSynchronizer), "BeginRelicPicking")]
internal static class BeginRelicPicking_Patch
{
	private const int MaxExtraRelics = 8;

	internal static void Postfix(TreasureRoomRelicSynchronizer __instance)
	{
		try
		{
			Chest.Begin(__instance);
			if (RunManager.Instance == null)
			{
				return;
			}
			IRunState runState = Sync.RunState(__instance);
			List<RelicModel> list = Sync.CurrentRelics(__instance);
			if (list != null && list.Count != 0)
			{
				int count = runState.Players.Count;
				int num = count + 1;
				Rng rng = Sync.Rng(__instance);
				RelicGrabBag relicGrabBag = Sync.GrabBag(__instance);
				int num2 = 0;
				while (list.Count < num && num2 < 8)
				{
					RelicRarity rarity = RelicFactory.RollRarity(rng);
					list.Add(relicGrabBag.PullFromFront(rarity, runState) ?? RelicFactory.FallbackRelic);
					num2++;
				}
				if (num2 > 0)
				{
					RunMarker.Boosted(runState);
					Sync.FireVotesChanged(__instance);
					Log.Info($"[RelicShare] {count} players in the party - added {num2} extra relic choice(s), {list.Count} total offered.", 0);
				}
			}
		}
		catch (Exception value)
		{
			Log.Error($"[RelicShare] Failed to add extra relic choice(s): {value}", 0);
		}
	}
}
