using System;
using System.Collections.Generic;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Screens.TreasureRoomRelic;

namespace RelicShare.V113;

internal static class Hands
{
	private static readonly AccessTools.FieldRef<NTreasureRoomRelicCollection, NHandImageCollection> CollectionRef = AccessTools.FieldRefAccess<NTreasureRoomRelicCollection, NHandImageCollection>("_hands");

	private static readonly AccessTools.FieldRef<NHandImageCollection, List<NHandImage>> HandsRef = AccessTools.FieldRefAccess<NHandImageCollection, List<NHandImage>>("_hands");

	private static readonly AccessTools.FieldRef<NHandImage, TextureRect> TextureRef = AccessTools.FieldRefAccess<NHandImage, TextureRect>("_textureRect");

	internal static Func<bool> LocalRepicking = () => false;

	internal static void ResetForRepick(NTreasureRoomRelicCollection? screen, Func<ulong, bool> stillPicking)
	{
		if (screen == null)
		{
			return;
		}
		try
		{
			NHandImageCollection nHandImageCollection = CollectionRef(screen);
			if (nHandImageCollection == null)
			{
				return;
			}
			int num = 0;
			foreach (NHandImage item in HandsRef(nHandImageCollection))
			{
				if (item?.Player == null || !GodotObject.IsInstanceValid(item))
				{
					continue;
				}
				bool flag = LocalContext.IsMe(item.Player);
				if (!stillPicking(item.Player.NetId))
				{
					item.AnimateAway();
					continue;
				}
				item.SetIsInFight(inFight: false);
				item.SetFrozenForRelicAwards(frozenForRelicAwards: false);
				TextureRect textureRect = TextureRef(item);
				if (textureRect != null)
				{
					textureRect.Texture = item.Player.Character.ArmPointingTexture;
					textureRect.Rotation = 0f;
				}
				item.Modulate = (flag ? Colors.White : new Color(0.5f, 0.5f, 0.5f, 0.5f));
				if (flag)
				{
					item.SetPointingPosition(screen.GetGlobalMousePosition());
				}
				num++;
			}
			ShowCursorIfRepicking();
			Log.Info($"[RelicShare] Re-pick: reset {num} hand(s); local player picking again: {LocalRepicking()}.", 0);
		}
		catch (Exception value)
		{
			Log.Error($"[RelicShare] Couldn't reset hands for the re-pick: {value}", 0);
		}
	}

	internal static void ShowCursorIfRepicking()
	{
		try
		{
			if (LocalRepicking())
			{
				NGame.Instance?.CursorManager?.SetCursorShown(show: true);
			}
		}
		catch (Exception value)
		{
			Log.Error($"[RelicShare] Couldn't show the cursor: {value}", 0);
		}
	}
}
