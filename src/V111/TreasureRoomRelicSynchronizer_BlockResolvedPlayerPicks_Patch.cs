using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Multiplayer.Game;

namespace RelicShare.V111;

[HarmonyPatch(typeof(TreasureRoomRelicSynchronizer), "PickRelicLocally")]
internal static class TreasureRoomRelicSynchronizer_BlockResolvedPlayerPicks_Patch
{
	private static readonly PropertyInfo LocalPlayerProperty = AccessTools.Property(typeof(TreasureRoomRelicSynchronizer), "LocalPlayer");

	internal static bool Prefix(TreasureRoomRelicSynchronizer __instance)
	{
		try
		{
			if (!TreasureRoomRelicSynchronizer_AwardRelics_Patch.TryGetNeedyPlayers(__instance, out List<Player> needyPlayers))
			{
				return true;
			}
			Player player = (Player)LocalPlayerProperty.GetValue(__instance);
			if (player != null && !needyPlayers.Contains(player))
			{
				Log.Info("[RelicShare] Ignored a relic click - this player already has a relic from this chest, only the still-needy player(s) get to pick again.", 0);
				return false;
			}
			return true;
		}
		catch (Exception value)
		{
			Log.Error($"[RelicShare] Resolved-player click check failed, letting the click through: {value}", 0);
			return true;
		}
	}
}
