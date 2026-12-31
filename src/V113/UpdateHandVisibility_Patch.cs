using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Screens.TreasureRoomRelic;

namespace RelicShare.V113;

[HarmonyPatch(typeof(NHandImageCollection), "UpdateHandVisibility")]
internal static class UpdateHandVisibility_Patch
{
	internal static void Postfix()
	{
		Hands.ShowCursorIfRepicking();
	}
}
