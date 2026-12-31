using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Screens.TreasureRoomRelic;

namespace RelicShare.V114;

[HarmonyPatch(typeof(NHandImage), "SetSkipped")]
internal static class SetSkipped_Patch
{
	internal static bool Prefix(NHandImage __instance)
	{
		Player player = __instance.Player;
		if (player != null)
		{
			return !Chest.ResolvedWithRelic.Contains(player.NetId);
		}
		return true;
	}
}
