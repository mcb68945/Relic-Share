using System;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;

namespace RelicShare.V111;

public static class RelicShareMod
{
	internal const string HarmonyId = "RelicShare";

	internal static Harmony? HarmonyInstance;

	private static bool _patched;

	public static void ModLoaded()
	{
		HarmonyInstance = new Harmony("RelicShare");
		ApplyEnabled(enabled: true);
		ModConfigBridge.DeferredRegister();
	}

	internal static void ApplyEnabled(bool enabled)
	{
		if (HarmonyInstance == null)
		{
			return;
		}
		if (enabled && !_patched)
		{
			try
			{
				// All game-version builds live in one DLL (the v0.115 mod rules forbid loading DLLs at runtime),
				// so patch only this build's namespace.
				foreach (Type type in AccessTools.GetTypesFromAssembly(typeof(RelicShareMod).Assembly))
				{
					if (type.Namespace == typeof(RelicShareMod).Namespace)
					{
						HarmonyInstance.CreateClassProcessor(type).Patch();
					}
				}
				_patched = true;
				Log.Info("[RelicShare] Mod enabled - patches applied.", 0);
				return;
			}
			catch (Exception value)
			{
				Log.Error($"[RelicShare] Failed to apply patches (the game may have changed since this mod was built) - rolling back to fully unpatched: {value}", 0);
				try
				{
					HarmonyInstance.UnpatchAll("RelicShare");
				}
				catch (Exception value2)
				{
					Log.Error($"[RelicShare] Rollback after a failed patch also failed: {value2}", 0);
				}
				_patched = false;
				return;
			}
		}
		if (enabled || !_patched)
		{
			return;
		}
		try
		{
			HarmonyInstance.UnpatchAll("RelicShare");
			Log.Info("[RelicShare] Mod disabled from Mod Settings - patches removed, native relic-picking behavior restored.", 0);
		}
		catch (Exception value3)
		{
			Log.Error($"[RelicShare] Failed to cleanly unpatch: {value3}", 0);
		}
		finally
		{
			_patched = false;
		}
	}
}
