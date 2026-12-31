using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Nodes.Screens.TreasureRoomRelic;

namespace RelicShare.V113;

internal static class HolderRemoval
{
	private static readonly Dictionary<List<NTreasureRoomRelicHolder>, List<int>> Pending = new Dictionary<List<NTreasureRoomRelicHolder>, List<int>>();

	public static void Defer(List<NTreasureRoomRelicHolder> holders, int index)
	{
		if (!Pending.TryGetValue(holders, out List<int> value))
		{
			value = (Pending[holders] = new List<int>());
		}
		value.Add(index);
	}

	internal static void Clear()
	{
		Pending.Clear();
	}

	internal static void Apply(List<NTreasureRoomRelicHolder> holders)
	{
		if (!Pending.Remove(holders, out List<int> value))
		{
			return;
		}
		foreach (int item in from i in value.Distinct()
			orderby i descending
			select i)
		{
			if (item >= 0 && item < holders.Count)
			{
				holders.RemoveAt(item);
			}
		}
		for (int j = 0; j < holders.Count; j++)
		{
			holders[j].Index = j;
		}
	}
}
