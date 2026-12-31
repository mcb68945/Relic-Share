using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Multiplayer.Game;

namespace RelicShare.V113;

[HarmonyPatch(typeof(TreasureRoomRelicSynchronizer), "PickRelicLocally")]
internal static class PickRelicLocally_Patch
{
	internal static bool Prefix(TreasureRoomRelicSynchronizer __instance)
	{
		try
		{
			if (Chest.Resolved.Count == 0 || !Chest.Applies(__instance))
			{
				return true;
			}
			Player player = Sync.LocalPlayer(__instance);
			if (player != null && Chest.Resolved.Contains(player.NetId))
			{
				Log.Info("[RelicShare] Ignored a pick from a player who's already done with this chest.", 0);
				return false;
			}
		}
		catch (Exception value)
		{
			Log.Error($"[RelicShare] PickRelicLocally check failed: {value}", 0);
		}
		return true;
	}
}
