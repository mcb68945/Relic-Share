using System;
using System.Collections.Generic;
using System.Reflection;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.TreasureRelicPicking;
using MegaCrit.Sts2.Core.Models;

namespace RelicShare.V111;

/// <summary>
/// This build runs only on v0.111 (live) but is compiled against the newest game libs, where RelicPickingResult gained a
/// required relicIndex and GenerateRelicFight a relicIndex parameter. These helpers reach the v0.111 shapes without
/// compiling references to members v0.111 doesn't have.
/// </summary>
internal static class V111Compat
{
	private static MethodInfo? _fight;

	public static RelicPickingResult GenerateRelicFight(List<Player> players, RelicModel relic, Func<RelicPickingFightMove> generateMove)
	{
		_fight ??= typeof(RelicPickingResult).GetMethod("GenerateRelicFight", BindingFlags.Public | BindingFlags.Static, null,
			new Type[3] { typeof(List<Player>), typeof(RelicModel), typeof(Func<RelicPickingFightMove>) }, null)
			?? throw new MissingMethodException("RelicPickingResult.GenerateRelicFight(players, relic, generateMove)");
		return (RelicPickingResult)_fight.Invoke(null, new object[3] { players, relic, generateMove })!;
	}

	public static RelicPickingResult NewResult(RelicPickingResultType type, RelicModel relic, Player? player)
	{
		// Activator skips the compile-time "required" check; v0.111 has no relicIndex field to set.
		RelicPickingResult r = (RelicPickingResult)Activator.CreateInstance(typeof(RelicPickingResult))!;
		r.type = type;
		r.relic = relic;
		r.player = player;
		return r;
	}
}
