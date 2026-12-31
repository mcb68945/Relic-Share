using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;

namespace RelicShare.V111;

internal static class RunMarker
{
	[HarmonyPatch(typeof(SaveManager), "SaveRunHistory")]
	internal static class SaveRunHistory_Patch
	{
		internal static void Prefix(RunHistory history)
		{
			try
			{
				if (history == null || !BoostedSeeds.Remove(history.Seed))
				{
					return;
				}
				Type type = history.GetType();
				PropertyInfo property = type.GetProperty("IsCustomGame");
				if (property != null && property.CanWrite)
				{
					property.SetValue(history, true);
				}
				else
				{
					PropertyInfo property2 = type.GetProperty("GameMode");
					if ((object)property2 != null && property2.CanWrite && Enum.TryParse(property2.PropertyType, "Custom", out object result))
					{
						property2.SetValue(history, result);
					}
				}
				Log.Info("[RelicShare] Run used Relic +1 chests; saved to history as a custom run.", 0);
			}
			catch (Exception ex)
			{
				Log.Error("[RelicShare] Couldn't mark run history: " + ex.Message, 0);
			}
		}
	}

	private static readonly HashSet<string> BoostedSeeds = new HashSet<string>();

	internal static void Boosted(IRunState? runState)
	{
		try
		{
			string text = runState?.Rng?.StringSeed;
			if (text != null && text.Length > 0)
			{
				BoostedSeeds.Add(text);
			}
		}
		catch
		{
		}
	}
}
