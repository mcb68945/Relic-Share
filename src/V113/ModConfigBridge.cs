using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Godot;
using MegaCrit.Sts2.Core.Logging;

namespace RelicShare.V113;

internal static class ModConfigBridge
{
	private const string ModId = "RelicShare";

	private static bool _available;

	private static bool _registered;

	private static Type? _apiType;

	private static Type? _entryType;

	private static Type? _configTypeEnum;

	internal static void DeferredRegister()
	{
		((SceneTree)Engine.GetMainLoop()).ProcessFrame += OnNextFrame;
	}

	private static void OnNextFrame()
	{
		((SceneTree)Engine.GetMainLoop()).ProcessFrame -= OnNextFrame;
		Detect();
		if (_available)
		{
			Register();
		}
	}

	private static void Detect()
	{
		try
		{
			Type[] source = AppDomain.CurrentDomain.GetAssemblies().SelectMany(delegate(Assembly a)
			{
				try
				{
					return a.GetTypes();
				}
				catch
				{
					return Type.EmptyTypes;
				}
			}).ToArray();
			_apiType = source.FirstOrDefault((Type t) => t.FullName == "ModConfig.ModConfigApi");
			_entryType = source.FirstOrDefault((Type t) => t.FullName == "ModConfig.ConfigEntry");
			_configTypeEnum = source.FirstOrDefault((Type t) => t.FullName == "ModConfig.ConfigType");
			_available = _apiType != null && _entryType != null && _configTypeEnum != null;
		}
		catch
		{
			_available = false;
		}
	}

	private static void Register()
	{
		if (_registered)
		{
			return;
		}
		_registered = true;
		try
		{
			Array array = BuildEntries();
			Dictionary<string, string> dictionary = new Dictionary<string, string> { ["en"] = Loc.T("Relic +1") };
			MethodInfo methodInfo = (from m in _apiType.GetMethods(BindingFlags.Static | BindingFlags.Public)
				where m.Name == "Register"
				orderby m.GetParameters().Length descending
				select m).First();
			if (methodInfo.GetParameters().Length == 4)
			{
				methodInfo.Invoke(null, new object[4]
				{
					"RelicShare",
					dictionary["en"],
					dictionary,
					array
				});
			}
			else
			{
				methodInfo.Invoke(null, new object[3]
				{
					"RelicShare",
					dictionary["en"],
					array
				});
			}
			RelicShareMod.ApplyEnabled(GetValue("modEnabled", fallback: true));
		}
		catch (Exception value)
		{
			Log.Warn($"[RelicShare] ModConfig registration failed, Relic Share remains always-on: {value}", 0);
		}
	}

	internal static T GetValue<T>(string key, T fallback)
	{
		if (!_available)
		{
			return fallback;
		}
		try
		{
			return (T)((_apiType.GetMethod("GetValue", BindingFlags.Static | BindingFlags.Public)?.MakeGenericMethod(typeof(T))?.Invoke(null, new object[2] { "RelicShare", key }) is T val) ? ((object)val) : ((object)fallback));
		}
		catch
		{
			return fallback;
		}
	}

	private static Array BuildEntries()
	{
		List<object> list = new List<object> { Entry(delegate(object cfg)
		{
			Set(cfg, "Key", "modEnabled");
			Set(cfg, "Label", Loc.T("Enable Relic +1"));
			Set(cfg, "Type", EnumVal("Toggle"));
			Set(cfg, "DefaultValue", true);
			Set(cfg, "Description", Loc.T("Chests offer one more relic than there are players, and tied players re-pick instead of getting a random leftover relic. Turn this off for a run without the extra relic. To play with someone who doesn't have Relic +1, untick it in the Mods list and restart the game."));
			Set(cfg, "OnChanged", (Action<object>)delegate(object v)
			{
				RelicShareMod.ApplyEnabled(Convert.ToBoolean(v));
			});
		}) };
		Array array = Array.CreateInstance(_entryType, list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			array.SetValue(list[i], i);
		}
		return array;
	}

	private static object Entry(Action<object> configure)
	{
		object obj = Activator.CreateInstance(_entryType);
		configure(obj);
		return obj;
	}

	private static void Set(object obj, string name, object value)
	{
		obj.GetType().GetProperty(name)?.SetValue(obj, value);
	}

	private static object EnumVal(string name)
	{
		return Enum.Parse(_configTypeEnum, name);
	}
}
