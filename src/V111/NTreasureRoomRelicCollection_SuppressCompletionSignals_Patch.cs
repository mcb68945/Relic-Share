using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Screens.TreasureRoomRelic;

namespace RelicShare.V111;

[HarmonyPatch]
internal static class NTreasureRoomRelicCollection_SuppressCompletionSignals_Patch
{
	[HarmonyPatch(typeof(NTreasureRoomRelicCollection), "InitializeRelics")]
	private static class CaptureInstance
	{
		internal static void Postfix(NTreasureRoomRelicCollection __instance)
		{
			Current = __instance;
			_beganAlreadySignaled = false;
			SuppressPickingComplete = false;
			OnSuppressedPickingComplete = null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CTranspiler_003Ed__8 : IEnumerable<CodeInstruction>, IEnumerable, IEnumerator<CodeInstruction>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private CodeInstruction _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private IEnumerable<CodeInstruction> instructions;

		public IEnumerable<CodeInstruction> _003C_003E3__instructions;

		private MethodInfo _003CsetResult_003E5__2;

		private MethodInfo _003CmaybeBegan_003E5__3;

		private MethodInfo _003CmaybeComplete_003E5__4;

		private List<CodeInstruction> _003Clist_003E5__5;

		private int _003Ci_003E5__6;

		CodeInstruction IEnumerator<CodeInstruction>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CTranspiler_003Ed__8(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003CsetResult_003E5__2 = null;
			_003CmaybeBegan_003E5__3 = null;
			_003CmaybeComplete_003E5__4 = null;
			_003Clist_003E5__5 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003CsetResult_003E5__2 = AccessTools.Method(typeof(TaskCompletionSource), "SetResult", Type.EmptyTypes);
				_003CmaybeBegan_003E5__3 = AccessTools.Method(typeof(NTreasureRoomRelicCollection_SuppressCompletionSignals_Patch), "MaybeSetBegan");
				_003CmaybeComplete_003E5__4 = AccessTools.Method(typeof(NTreasureRoomRelicCollection_SuppressCompletionSignals_Patch), "MaybeSetComplete");
				_003Clist_003E5__5 = instructions.ToList();
				_003Ci_003E5__6 = 0;
				break;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0163;
			case 2:
				{
					_003C_003E1__state = -1;
					goto IL_0163;
				}
				IL_0163:
				_003Ci_003E5__6++;
				break;
			}
			if (_003Ci_003E5__6 < _003Clist_003E5__5.Count)
			{
				CodeInstruction code = _003Clist_003E5__5[_003Ci_003E5__6];
				if (code.Calls(_003CsetResult_003E5__2))
				{
					FieldInfo fieldInfo = null;
					int num = _003Ci_003E5__6 - 1;
					while (num >= 0 && num >= _003Ci_003E5__6 - 6)
					{
						if (_003Clist_003E5__5[num].operand is FieldInfo fieldInfo2)
						{
							fieldInfo = fieldInfo2;
							break;
						}
						num--;
					}
					bool flag = fieldInfo?.Name.Contains("Complete", StringComparison.OrdinalIgnoreCase) ?? false;
					_003C_003E2__current = new CodeInstruction(OpCodes.Call, flag ? _003CmaybeComplete_003E5__4 : _003CmaybeBegan_003E5__3);
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003E2__current = code;
				_003C_003E1__state = 2;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<CodeInstruction> IEnumerable<CodeInstruction>.GetEnumerator()
		{
			_003CTranspiler_003Ed__8 _003CTranspiler_003Ed__;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CTranspiler_003Ed__ = this;
			}
			else
			{
				_003CTranspiler_003Ed__ = new _003CTranspiler_003Ed__8(0);
			}
			_003CTranspiler_003Ed__.instructions = _003C_003E3__instructions;
			return _003CTranspiler_003Ed__;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<CodeInstruction>)this).GetEnumerator();
		}
	}

	internal static NTreasureRoomRelicCollection? Current;

	internal static bool SuppressPickingComplete;

	internal static Action? OnSuppressedPickingComplete;

	private static bool _beganAlreadySignaled;

	internal static void MaybeSetBegan(TaskCompletionSource tcs)
	{
		if (!_beganAlreadySignaled)
		{
			_beganAlreadySignaled = true;
			tcs.SetResult();
		}
	}

	internal static void MaybeSetComplete(TaskCompletionSource tcs)
	{
		if (SuppressPickingComplete)
		{
			OnSuppressedPickingComplete?.Invoke();
		}
		else
		{
			tcs.SetResult();
		}
	}

	private static MethodBase TargetMethod()
	{
		return AccessTools.Method(typeof(NTreasureRoomRelicCollection).GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic).First((Type t) => t.Name.Contains("AnimateRelicAwards")), "MoveNext");
	}

	[IteratorStateMachine(typeof(_003CTranspiler_003Ed__8))]
	private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CTranspiler_003Ed__8(-2)
		{
			_003C_003E3__instructions = instructions
		};
	}
}
