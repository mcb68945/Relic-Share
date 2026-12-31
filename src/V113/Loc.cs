using System.Collections.Generic;
using MegaCrit.Sts2.Core.Localization;

namespace RelicShare.V113;

internal static class Loc
{
	private static readonly Dictionary<string, string> ZhMap = new Dictionary<string, string>
	{
		["Relic +1"] = "遗物+1",
		["Enable Relic +1"] = "启用 遗物+1",
		["Chests offer one more relic than there are players, and tied players re-pick instead of getting a random leftover relic. Turn this off for a run without the extra relic. To play with someone who doesn't have Relic +1, untick it in the Mods list and restart the game."] = "宝箱提供的遗物比玩家人数多一件；平局时输的一方可以重新选择，而不是随机拿到剩下的遗物。关闭后本局不会多出遗物。要和没有安装此模组的人一起玩，请在模组列表中取消勾选它并重启游戏。"
	};

	private static bool Zh
	{
		get
		{
			try
			{
				return LocManager.Instance?.Language == "zhs";
			}
			catch
			{
				return false;
			}
		}
	}

	public static string T(string en)
	{
		if (!Zh || !ZhMap.TryGetValue(en, out string value))
		{
			return en;
		}
		return value;
	}
}
