using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Runs;

namespace RelicShare.V111;

[HarmonyPatch(typeof(TreasureRoomRelicSynchronizer), "BeginRelicPicking")]
internal static class TreasureRoomRelicSynchronizer_BeginRelicPicking_Patch
{
	private static readonly FieldInfo PlayerCollectionField = AccessTools.Field(typeof(TreasureRoomRelicSynchronizer), "_playerCollection");

	private static readonly FieldInfo RngField = AccessTools.Field(typeof(TreasureRoomRelicSynchronizer), "_rng");

	private static readonly FieldInfo SharedGrabBagField = AccessTools.Field(typeof(TreasureRoomRelicSynchronizer), "_sharedGrabBag");

	private static readonly FieldInfo CurrentRelicsField = AccessTools.Field(typeof(TreasureRoomRelicSynchronizer), "_currentRelics");

	private static readonly FieldInfo VotesChangedField = AccessTools.Field(typeof(TreasureRoomRelicSynchronizer), "VotesChanged");

	private static readonly MethodInfo RollRarityByRng = AccessTools.Method(typeof(RelicFactory), "RollRarity", new Type[1] { typeof(Rng) });

	private const int MaxExtraRelics = 8;

	internal static void Postfix(TreasureRoomRelicSynchronizer __instance)
	{
		try
		{
			if (!(PlayerCollectionField.GetValue(__instance) is IPlayerCollection playerCollection))
			{
				return;
			}
			IReadOnlyList<Player> players = playerCollection.Players;
			int count = players.Count;
			if (count < 1 || !(CurrentRelicsField.GetValue(__instance) is IList { Count: not 0 } list))
			{
				return;
			}
			int num = count + 1;
			if (list.Count >= num)
			{
				return;
			}
			if (!(RngField.GetValue(__instance) is Rng rng) || !(SharedGrabBagField.GetValue(__instance) is RelicGrabBag relicGrabBag))
			{
				Log.Info("[RelicShare] Couldn't reach the shared Rng/grab bag - skipping the extra relic choice.", 0);
				return;
			}
			IRunState runState = players.FirstOrDefault()?.RunState;
			if (runState == null)
			{
				return;
			}
			int num2 = 0;
			while (list.Count < num && num2 < 8)
			{
				RelicRarity rarity = (RelicRarity)RollRarityByRng.Invoke(null, new object[1] { rng });
				RelicModel value = relicGrabBag.PullFromFront(rarity, runState) ?? RelicFactory.FallbackRelic;
				list.Add(value);
				num2++;
			}
			if (num2 > 0)
			{
				RunMarker.Boosted(runState);
				if (VotesChangedField.GetValue(__instance) is Action action)
				{
					action();
				}
				Log.Info($"[RelicShare] {count} players in the party - added {num2} extra relic choice(s), {list.Count} total offered.", 0);
			}
		}
		catch (Exception value2)
		{
			Log.Error($"[RelicShare] Failed to add extra relic choice(s): {value2}", 0);
		}
	}
}
