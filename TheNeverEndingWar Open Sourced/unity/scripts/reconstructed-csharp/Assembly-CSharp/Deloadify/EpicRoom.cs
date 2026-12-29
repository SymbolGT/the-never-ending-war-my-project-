using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Epic.OnlineServices;
using Epic.OnlineServices.Lobby;
using Epic.OnlineServices.P2P;
using PlayEveryWare.EpicOnlineServices;
using UnityEngine;
using UnityEngine.Events;

namespace Deloadify;

[Token(Token = "0x2000249")]
public class EpicRoom : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x200024A")]
	public class PlayerEvent : UnityEvent<string>
	{
		[Token(Token = "0x60012EB")]
		[Address(RVA = "0x1A719F0", Offset = "0x1A6D9F0", Length = "0x8")]
		public PlayerEvent()
		{
			// not recovered: Method not found @23F7A14
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200024C")]
	private sealed class _003C_003Ec__DisplayClass16_0
	{
		[Token(Token = "0x40017F9")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public Task<bool> task;

		[Token(Token = "0x60012F2")]
		[Address(RVA = "0x1A71B08", Offset = "0x1A6DB08", Length = "0x8")]
		public _003C_003Ec__DisplayClass16_0()
		{
		}

		[Token(Token = "0x60012F3")]
		[Address(RVA = "0x1A71B10", Offset = "0x1A6DB10", Length = "0x18")]
		internal bool _003CWatch_003Eb__2()
		{
			if (task != null)
			{
				return task.IsCompleted;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200024D")]
	private sealed class _003C_003Ec__DisplayClass21_0
	{
		[Token(Token = "0x40017FA")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string[] dead;

		[Token(Token = "0x40017FB")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public Func<ProductUserId, bool> _003C_003E9__0;

		[Token(Token = "0x60012F4")]
		[Address(RVA = "0x1A71B28", Offset = "0x1A6DB28", Length = "0x8")]
		public _003C_003Ec__DisplayClass21_0()
		{
		}

		[Token(Token = "0x60012F5")]
		[Address(RVA = "0x1A71B30", Offset = "0x1A6DB30", Length = "0x6C")]
		internal bool _003CCheckAll_003Eb__0(ProductUserId _1)
		{
			if ((object)_1 != null)
			{
				nint num = (nint)_1;
				// not recovered: Indirect call: [v38 @ X8_v3 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
				System.__Canon value = default;
				return ((IEnumerable<System.__Canon>)(object)dead).Contains(value);
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x200024E")]
	private struct _003CCheck_003Ed__12 : IAsyncStateMachine
	{
		[Token(Token = "0x40017FC")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40017FD")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		[Token(Token = "0x40017FE")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public ProductUserId player;

		[Token(Token = "0x40017FF")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private string _003Cid_003E5__2;

		[Token(Token = "0x4001800")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<string[]> _003C_003Eu__1;

		[Token(Token = "0x60012F6")]
		[Address(RVA = "0x1A71B9C", Offset = "0x1A6DB9C", Length = "0x3A0")]
		private unsafe void MoveNext()
		{
			bool result;
			TaskAwaiter<System.__Canon> taskAwaiter;
			nint num2 = default;
			if (_003C_003E1__state != 0)
			{
				ProductUserId productUserId = player;
				if ((object)player == null)
				{
					NullReferenceException ex = new NullReferenceException();
					goto IL_02fd;
				}
				nint num = (nint)productUserId;
				// not recovered: Indirect call: [v62 @ X8_v26 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
				object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
				object obj2 = default;
				obj = obj2;
				// not recovered: Method not found @1833880
				if (RpcGuard.IsAllowed((string)obj))
				{
					result = true;
					goto IL_04b4;
				}
				// not recovered: Unmanaged memory load: [3CD4B68]
				object obj3 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				string[] array = default;
				bool flag = array == null;
				num2 = 1;
				if (flag)
				{
					goto IL_030b;
				}
				bool flag2 = array.Length == 0;
				num2 = 1;
				if (flag2)
				{
					goto IL_0319;
				}
				object obj4 = array + 32;
				obj4 = obj;
				// not recovered: Method not found @1833880
				Task<string[]> dead = Guard.GetDead(array, _2: false);
				bool flag3 = dead == null;
				num2 = unchecked((nint)null);
				if (flag3)
				{
					goto IL_0327;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj6 = default;
				object obj5 = obj6 & 1;
				bool flag4 = obj5 == null;
				TaskAwaiter<System.__Canon> awaiter = default;
				taskAwaiter = awaiter;
				if (flag4)
				{
					_003C_003E1__state = 0;
					object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
					obj7 = awaiter;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<bool>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter<string[]>)0;
				_003C_003E1__state = -1;
				taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			}
			System.__Canon result2 = taskAwaiter.GetResult();
			bool flag5 = result2 == null;
			num2 = unchecked((nint)null);
			if (flag5)
			{
				goto IL_02fd;
			}
			// not recovered: Unmanaged memory load: [v88 @ X0_v45 (System.__Canon)+18]
			if ((nint)0 != 0)
			{
				result = false;
			}
			else
			{
				bool flag6 = _003C_003E1__state == 0;
				object obj8 = !flag6;
				if (obj8 == null)
				{
				}
				RpcGuard.Allow(_003Cid_003E5__2);
				// not recovered: Unmanaged memory load: [v88 @ X0_v45 (System.__Canon)+18]
				bool flag7 = (nint)0 == 0;
				result = flag7;
			}
			goto IL_04b4;
			IL_02fd:
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_030b;
			IL_0327:
			NullReferenceException ex3 = new NullReferenceException();
			bool flag8 = num2 != 1;
			NullReferenceException ex4 = ex3;
			if (!flag8)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj9 = 0;
				object obj11 = default;
				object obj10 = obj11;
				// not recovered: Method not found @1834088
				object obj13 = default;
				object obj12 = obj13 & 1;
				if (obj12 != null)
				{
					object obj14 = 0;
					object obj16 = default;
					object obj15 = (object)(&obj16);
					object obj17 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					object obj18 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
					obj18 = 0;
					// not recovered: Method not found @1833880
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @18338E0
					AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<bool>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Unmanaged memory load: [v352 @ X20_v8+v251 @ X22_v3*8]
					((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder2)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj19 = obj11;
				num2 = 61776440;
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				NullReferenceException ex5 = default;
				ex4 = ex5;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_0319:
			IndexOutOfRangeException ex6 = new IndexOutOfRangeException();
			goto IL_0327;
			IL_04b4:
			object obj20 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj20 = 0;
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<bool>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @1833880
			((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder3)->SetResult(result);
			return;
			IL_030b:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_0319;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60012F7")]
		[Address(RVA = "0x1A7215C", Offset = "0x1A6E15C", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine _1)
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @22DEB70
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x200024F")]
	private struct _003CCheckAll_003Ed__21 : IAsyncStateMachine
	{
		[Token(Token = "0x4001801")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4001802")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		[Token(Token = "0x4001803")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string[] ids;

		[Token(Token = "0x4001804")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private _003C_003Ec__DisplayClass21_0 _003C_003E8__1;

		[Token(Token = "0x4001805")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		public EpicRoom _003C_003E4__this;

		[Token(Token = "0x4001806")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		public List<ProductUserId> members;

		[Token(Token = "0x4001807")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
		public ProductUserId owner;

		[Token(Token = "0x4001808")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x48")]
		private string _003Croom_003E5__2;

		[Token(Token = "0x4001809")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x50")]
		private TaskAwaiter<string[]> _003C_003Eu__1;

		[Token(Token = "0x60012F8")]
		[Address(RVA = "0x1A721C4", Offset = "0x1A6E1C4", Length = "0x944")]
		private unsafe void MoveNext()
		{
			// not recovered: Unmanaged memory load: [3CD88E8]
			object obj = 0;
			EpicRoom epicRoom = _003C_003E4__this;
			int num;
			TaskAwaiter<System.__Canon> taskAwaiter;
			object obj11;
			object obj8;
			if (_003C_003E1__state != 0)
			{
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v68 @ X0_v149+98]
				object obj3 = 0;
				object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 72));
				obj4 = obj3;
				// not recovered: Method not found @1833880
				if (_003C_003E1__state != 0)
				{
					// not recovered: Unmanaged memory load: [3CD89C8]
					object obj5 = 0;
					object obj6 = new object();
					object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
					obj7 = obj6;
					// not recovered: Method not found @1833880
					Task<string[]> dead = Guard.GetDead(ids);
					bool flag = dead == null;
					obj8 = obj6;
					if (flag)
					{
						goto IL_0aa0;
					}
					// not recovered: Method not found @23A211C
					// not recovered: Method not found @2380FC0
					object obj10 = default;
					object obj9 = obj10 & 1;
					TaskAwaiter<System.__Canon> awaiter = default;
					if (obj9 != null)
					{
						num = _003C_003E1__state;
						taskAwaiter = awaiter;
						obj11 = 1;
						goto IL_0e43;
					}
					_003C_003E1__state = 0;
					object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 80));
					obj12 = awaiter;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<bool>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
				obj11 = 1;
			}
			else
			{
				obj11 = 0;
			}
			_003C_003Eu__1 = (TaskAwaiter<string[]>)0;
			_003C_003E1__state = -1;
			num = -1;
			taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			goto IL_0e43;
			IL_0a27:
			NullReferenceException ex = new NullReferenceException();
			goto IL_0a35;
			IL_116e:
			object obj13 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 72));
			obj13 = 0;
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<bool>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @1833880
			bool flag2;
			if (flag2)
			{
			}
			bool result;
			((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder2)->SetResult(result);
			return;
			IL_0a19:
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_0a27;
			IL_0a6d:
			NullReferenceException ex3 = new NullReferenceException();
			goto IL_0a7b;
			IL_0a35:
			NullReferenceException ex4 = new NullReferenceException();
			goto IL_0a43;
			IL_0818:
			// not recovered: Method not found @186D9C8
			ProductUserId productUserId = null;
			goto IL_10bf;
			IL_0a43:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_0a51;
			IL_10bf:
			// not recovered: Unmanaged memory load: [v1434 @ X0_v65+8]
			System.__Canon _Canon = (System.__Canon)0;
			// not recovered: Indirect call: [v1434 @ X0_v65] (should have been resolved before IL gen)
			goto IL_0a7b;
			IL_0e43:
			System.__Canon result2 = taskAwaiter.GetResult();
			bool flag3 = _003C_003E8__1 == null;
			_Canon = result2;
			if (flag3)
			{
				goto IL_0a19;
			}
			object obj14 = _003C_003E8__1 + 16;
			obj14 = result2;
			// not recovered: Method not found @1833880
			object obj15 = obj;
			bool flag4 = obj11 == null;
			object obj16 = !flag4;
			if (obj16 == null)
			{
			}
			// not recovered: Unmanaged memory load: [v250 @ X0_v35+98]
			object obj17 = 0;
			bool flag5 = (string)obj17 != _003Croom_003E5__2;
			bool flag6 = !flag5;
			object obj18 = !flag6;
			productUserId = null;
			bool flag15 = default;
			if (obj18 == null)
			{
				_003C_003Ec__DisplayClass21_0 obj19 = _003C_003E8__1;
				bool flag7 = _003C_003E8__1 == null;
				productUserId = null;
				_Canon = (System.__Canon)(object)_003Croom_003E5__2;
				if (flag7)
				{
					goto IL_0a27;
				}
				RpcGuard.Sort(ids, obj19.dead);
				bool flag8 = (object)_003C_003E4__this == null;
				productUserId = null;
				_Canon = (System.__Canon)(object)obj19.dead;
				if (flag8)
				{
					goto IL_0a35;
				}
				_003C_003Ec__DisplayClass21_0 obj20 = _003C_003E8__1;
				bool flag9 = _003C_003E8__1 == null;
				productUserId = null;
				_Canon = (System.__Canon)(object)obj19.dead;
				if (flag9)
				{
					goto IL_0a43;
				}
				bool flag10 = epicRoom.warned == null;
				productUserId = null;
				_Canon = (System.__Canon)(object)obj19.dead;
				if (flag10)
				{
					goto IL_0a51;
				}
				// not recovered: Unmanaged memory load: [3CD89A8]
				object obj21 = 0;
				productUserId = (ProductUserId)obj21;
				((HashSet<System.__Canon>)(object)epicRoom.warned).IntersectWith((IEnumerable<System.__Canon>)(object)obj20.dead);
				bool flag11 = _003C_003E8__1 == null;
				_Canon = (System.__Canon)(object)obj20.dead;
				if (flag11)
				{
					goto IL_0a5f;
				}
				object obj22 = _003C_003E8__1 + 24;
				Func<System.__Canon, bool> func = (Func<System.__Canon, bool>)obj22;
				bool flag12 = obj22 == null;
				object obj23 = !flag12;
				if (obj23 == null)
				{
					// not recovered: Unmanaged memory load: [3CD89A0]
					object obj24 = 0;
					object obj25 = default;
					Func<System.__Canon, bool> func2 = new Func<System.__Canon, bool>(_003C_003E8__1, (IntPtr)obj25);
					// not recovered: Unmanaged memory load: [3CD89C0]
					obj25 = 0;
					obj22 = func2;
					// not recovered: Method not found @1833880
					func = func2;
				}
				// not recovered: Unmanaged memory load: [3CD8998]
				object obj26 = 0;
				productUserId = (ProductUserId)obj26;
				IEnumerable<System.__Canon> enumerable = ((IEnumerable<System.__Canon>)members).Where(func);
				bool flag13 = enumerable == null;
				_Canon = (System.__Canon)(object)func;
				if (flag13)
				{
					goto IL_0a6d;
				}
				nint num2 = (nint)enumerable;
				// not recovered: Unmanaged memory load: [3CD89B0]
				object obj27 = 0;
				// not recovered: Unmanaged memory load: [v1017 @ X8_v28 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.__Canon>>)+126]
				object obj28 = 0;
				// not recovered: Unmanaged memory load: [v1017 @ X8_v28 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.__Canon>>)+126]
				if ((nint)0 == 0)
				{
					goto IL_0472;
				}
				// not recovered: Unmanaged memory load: [v1017 @ X8_v28 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.__Canon>>)+90]
				object obj29 = (nint)0 + (nint)8;
				bool flag14 = flag15;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v1080 @ X10_v41-8]
					object obj30 = 0 - obj27;
					// not recovered: Unmanaged memory load: [v1080 @ X10_v41-8]
					if (0 == (nint)obj27)
					{
						break;
					}
					obj28--;
					obj30 = obj28 - 1;
					bool flag16 = obj30 == null;
					obj27 = obj29 + 16;
					flag15 = (nint)obj28 != 1;
					flag14 = flag15;
					obj29 = obj27;
					if (flag15)
					{
						continue;
					}
					goto IL_0472;
				}
				object obj31 = num2 + obj29;
				object obj32 = obj31 + 304;
				flag15 = flag14;
				obj27 = obj29;
				goto IL_0f3e;
			}
			flag2 = true;
			result = true;
			goto IL_116e;
			IL_0472:
			// not recovered: Method not found @186D9C8
			productUserId = null;
			goto IL_0f3e;
			IL_0f3e:
			// not recovered: Unmanaged memory load: [v1125 @ X0_v46+8]
			ProductUserId productUserId2 = (ProductUserId)0;
			// not recovered: Indirect call: [v1125 @ X0_v46] (should have been resolved before IL gen)
			// not recovered: Unmanaged memory load: [3CD4D10]
			object obj33 = 0;
			// not recovered: Unmanaged memory load: [3CD89B8]
			object obj34 = 0;
			object obj35 = default;
			object obj42 = default;
			ProductUserId productUserId3 = default;
			while (true)
			{
				if (obj35 != null)
				{
					object obj36 = obj35;
					// not recovered: Unmanaged memory load: [v1186 @ X8_v34+126]
					object obj37 = 0;
					// not recovered: Unmanaged memory load: [v1186 @ X8_v34+126]
					if ((nint)0 == 0)
					{
						goto IL_05d2;
					}
					// not recovered: Unmanaged memory load: [v1186 @ X8_v34+90]
					object obj38 = (nint)0 + (nint)8;
					bool flag17 = flag15;
					object obj27;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v1259 @ X10_v36-8]
						object obj30 = 0 - obj33;
						// not recovered: Unmanaged memory load: [v1259 @ X10_v36-8]
						if (0 == (nint)obj33)
						{
							break;
						}
						obj37--;
						obj30 = obj37 - 1;
						bool flag16 = obj30 == null;
						obj27 = obj38 + 16;
						flag15 = (nint)obj37 != 1;
						flag17 = flag15;
						obj38 = obj27;
						if (flag15)
						{
							continue;
						}
						goto IL_05d2;
					}
					object obj39 = obj36 + obj38;
					object obj40 = obj39 + 304;
					flag15 = flag17;
					obj27 = obj38;
					goto IL_0fbe;
				}
				NullReferenceException ex6 = new NullReferenceException();
				_Canon = (System.__Canon)(object)productUserId2;
				goto IL_0a0b;
				IL_0fbe:
				// not recovered: Unmanaged memory load: [v1275 @ X0_v53+8]
				_Canon = (System.__Canon)0;
				// not recovered: Indirect call: [v1275 @ X0_v53] (should have been resolved before IL gen)
				object obj41 = obj42 & 1;
				if (obj41 == null)
				{
					break;
				}
				if (obj35 != null)
				{
					object obj43 = obj35;
					// not recovered: Unmanaged memory load: [v1280 @ X8_v51+126]
					object obj44 = 0;
					// not recovered: Unmanaged memory load: [v1280 @ X8_v51+126]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v1280 @ X8_v51+90]
						object obj45 = (nint)0 + (nint)8;
						bool flag18 = flag15;
						object obj27;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v1349 @ X10_v31-8]
							object obj30 = 0 - obj34;
							// not recovered: Unmanaged memory load: [v1349 @ X10_v31-8]
							if (0 == (nint)obj34)
							{
								break;
							}
							obj44--;
							obj30 = obj44 - 1;
							bool flag16 = obj30 == null;
							obj27 = obj45 + 16;
							flag15 = (nint)obj44 != 1;
							flag18 = flag15;
							obj45 = obj27;
							if (flag15)
							{
								continue;
							}
							goto IL_0703;
						}
						object obj46 = obj43 + obj45;
						object obj47 = obj46 + 304;
						flag15 = flag18;
						obj27 = obj45;
						goto IL_1043;
					}
					goto IL_0703;
				}
				goto IL_0a0b;
				IL_0703:
				// not recovered: Method not found @186D9C8
				productUserId = null;
				goto IL_1043;
				IL_1043:
				// not recovered: Indirect call: [v1371 @ X0_v71] (should have been resolved before IL gen)
				productUserId = owner;
				_003C_003E4__this.Remove(productUserId3, owner);
				productUserId2 = productUserId3;
				continue;
				IL_0a0b:
				NullReferenceException ex7 = new NullReferenceException();
				goto IL_0a19;
				IL_05d2:
				// not recovered: Method not found @186D9C8
				productUserId = null;
				goto IL_0fbe;
			}
			object obj48 = (object)(&num);
			object obj49 = obj48 & 0x80000000L;
			if (obj49 != null)
			{
				object obj51 = default;
				object obj50 = (object)(&obj51);
				object obj52 = obj50;
				if (obj50 != null)
				{
					object obj53 = obj52;
					// not recovered: Unmanaged memory load: [3CD4D08]
					object obj54 = 0;
					// not recovered: Unmanaged memory load: [v1361 @ X8_v47+126]
					object obj55 = 0;
					// not recovered: Unmanaged memory load: [v1361 @ X8_v47+126]
					if ((nint)0 == 0)
					{
						goto IL_0818;
					}
					// not recovered: Unmanaged memory load: [v1361 @ X8_v47+90]
					object obj56 = (nint)0 + (nint)8;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v1416 @ X10_v25-8]
						if (0 == (nint)obj54)
						{
							break;
						}
						obj55--;
						obj56 += 16;
						if ((nint)obj55 != 1)
						{
							continue;
						}
						goto IL_0818;
					}
					object obj57 = obj53 + obj56;
					object obj58 = obj57 + 304;
					goto IL_10bf;
				}
			}
			goto IL_0a7b;
			IL_0a5f:
			NullReferenceException ex8 = new NullReferenceException();
			goto IL_0a6d;
			IL_0a51:
			NullReferenceException ex9 = new NullReferenceException();
			goto IL_0a5f;
			IL_0aa0:
			NullReferenceException ex10 = new NullReferenceException();
			NullReferenceException ex11 = new NullReferenceException();
			NullReferenceException ex12 = new NullReferenceException();
			NullReferenceException ex13 = new NullReferenceException();
			bool flag19 = (nint)obj8 != 1;
			object obj59 = 0;
			NullReferenceException ex14 = ex13;
			object obj60 = obj8;
			object obj69 = default;
			if (!flag19)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj61 = 0;
				object obj63 = default;
				object obj62 = obj63;
				obj8 = obj62;
				// not recovered: Method not found @1834088
				object obj65 = default;
				object obj64 = obj65 & 1;
				if (obj64 == null)
				{
					// not recovered: Method not found @3AE3E10
					object obj66 = obj63;
					obj8 = 61775872 + 568;
					// not recovered: Method not found @3AE3E20
					productUserId = null;
					goto IL_0d8d;
				}
				object obj67 = 0;
				object obj68 = (object)(&obj69);
				object obj70 = 0;
				// not recovered: Method not found @3AE3D80
				// not recovered: Unmanaged memory load: [v956 @ X20_v12+v542 @ X21_v32*8]
				object obj71 = 0;
				// not recovered: Unmanaged memory load: [v956 @ X20_v12+v542 @ X21_v32*8]
				if ((nint)0 != 0)
				{
					object obj72 = obj71;
					// not recovered: Indirect call: [v1091 @ X8_v79+180] (should have been resolved before IL gen)
					// not recovered: Method not found @18338E0
					string text = default;
					string text2 = default;
					string message = text + text2;
					// not recovered: Method not found @18338E0
					Debug.LogWarning(message);
					productUserId = null;
					flag2 = true;
					result = false;
					goto IL_116e;
				}
				NullReferenceException ex15 = new NullReferenceException();
				obj59 = 1;
				ex14 = ex15;
				obj60 = obj8;
			}
			if ((nint)obj60 == 1)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj73 = 0;
				object obj75 = default;
				object obj74 = obj75;
				// not recovered: Method not found @1834088
				object obj77 = default;
				object obj76 = obj77 & 1;
				if (obj76 != null)
				{
					object obj78 = (object)(&obj69);
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					object obj79 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 72));
					obj79 = 0;
					// not recovered: Method not found @1833880
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @18338E0
					AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<bool>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Unmanaged memory load: [v1065 @ X20_v7+v941 @ stack_-60_v3*8]
					((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder3)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj80 = obj75;
				obj8 = 61775872 + 568;
				// not recovered: Method not found @3AE3E20
				productUserId = null;
				goto IL_0d8d;
			}
			goto IL_0da4;
			IL_0d8d:
			// not recovered: Method not found @3AE3D80
			NullReferenceException ex16 = default;
			ex14 = ex16;
			goto IL_0da4;
			IL_0da4:
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_0a7b:
			OutOfMemoryException ex17 = new OutOfMemoryException();
			obj8 = _Canon;
			// not recovered: Method not found @186C100
			goto IL_0aa0;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60012F9")]
		[Address(RVA = "0x1A72C68", Offset = "0x1A6EC68", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine _1)
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @22DEB70
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000250")]
	private struct _003CCheckPeer_003Ed__18 : IAsyncStateMachine
	{
		[Token(Token = "0x400180A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400180B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x400180C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public ProductUserId player;

		[Token(Token = "0x400180D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<bool> _003C_003Eu__1;

		[Token(Token = "0x60012FA")]
		[Address(RVA = "0x1A72CD0", Offset = "0x1A6ECD0", Length = "0x34C")]
		private unsafe void MoveNext()
		{
			TaskAwaiter<bool> taskAwaiter;
			NullReferenceException ex2;
			if (_003C_003E1__state != 0)
			{
				Task<bool> task = Check(player);
				if (task == null)
				{
					NullReferenceException ex = new NullReferenceException();
					// not recovered: Unmanaged memory load: [3CD4FE8]
					object obj = 0;
					nint num = default;
					bool flag = num != 1;
					object obj2 = 0;
					ex2 = ex;
					object obj11 = default;
					if (!flag)
					{
						// not recovered: Method not found @3AE3D70
						object obj4 = default;
						object obj3 = obj4;
						num = (nint)obj3;
						// not recovered: Method not found @1834088
						object obj6 = default;
						object obj5 = obj6 & 1;
						if (obj5 == null)
						{
							// not recovered: Method not found @3AE3E10
							object obj7 = obj4;
							num = 61776440;
							// not recovered: Method not found @3AE3E20
							object obj8 = 0;
							goto IL_03c9;
						}
						object obj9 = 0;
						object obj10 = (object)(&obj11);
						object obj12 = 0;
						// not recovered: Method not found @3AE3D80
						// not recovered: Unmanaged memory load: [v314 @ X20_v17+v316 @ X21_v10*8]
						object obj13 = 0;
						// not recovered: Method not found @18338E0
						Close(player);
						// not recovered: Unmanaged memory load: [v314 @ X20_v17+v316 @ X21_v10*8]
						if ((nint)0 != 0)
						{
							object obj14 = obj13;
							// not recovered: Indirect call: [v352 @ X8_v25+180] (should have been resolved before IL gen)
							// not recovered: Method not found @18338E0
							string text = default;
							string text2 = default;
							string message = text + text2;
							// not recovered: Method not found @18338E0
							Debug.LogWarning(message);
							goto IL_00ef;
						}
						NullReferenceException ex3 = new NullReferenceException();
						obj2 = 1;
						ex2 = ex3;
					}
					if (num == 1)
					{
						// not recovered: Method not found @3AE3D70
						object obj16 = default;
						object obj15 = obj16;
						// not recovered: Method not found @1834088
						object obj18 = default;
						object obj17 = obj18 & 1;
						if (obj17 != null)
						{
							object obj19 = (object)(&obj11);
							// not recovered: Method not found @3AE3D80
							_003C_003E1__state = -2;
							AsyncVoidMethodBuilder asyncVoidMethodBuilder = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							// not recovered: Unmanaged memory load: [v206 @ X20_v12+v220 @ stack_-40_v4*8]
							((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder)->SetException((Exception)0);
							return;
						}
						// not recovered: Method not found @3AE3E10
						object obj20 = obj16;
						num = 61776440;
						// not recovered: Method not found @3AE3E20
						object obj8 = 0;
						goto IL_03c9;
					}
					goto IL_03e0;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj22 = default;
				object obj21 = obj22 & 1;
				TaskAwaiter<bool> awaiter = default;
				if (obj21 == null)
				{
					_003C_003E1__state = 0;
					object obj23 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
					obj23 = awaiter;
					// not recovered: Method not found @1833880
					AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
				taskAwaiter = awaiter;
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter<bool>)0;
				_003C_003E1__state = -1;
				taskAwaiter = _003C_003Eu__1;
			}
			bool result = taskAwaiter.GetResult();
			bool flag2 = !result;
			object obj24 = !flag2;
			if (obj24 == null)
			{
				bool flag3 = _003C_003E1__state == 0;
				object obj25 = !flag3;
				if (obj25 == null)
				{
				}
				Close(player);
			}
			goto IL_00ef;
			IL_03e0:
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_00ef:
			_003C_003E1__state = -2;
			AsyncVoidMethodBuilder asyncVoidMethodBuilder3 = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder3)->SetResult();
			return;
			IL_03c9:
			// not recovered: Method not found @3AE3D80
			NullReferenceException ex4 = default;
			ex2 = ex4;
			goto IL_03e0;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60012FB")]
		[Address(RVA = "0x1A7301C", Offset = "0x1A6F01C", Length = "0xC")]
		private unsafe void SetStateMachine(IAsyncStateMachine _1)
		{
			AsyncVoidMethodBuilder asyncVoidMethodBuilder = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder)->SetStateMachine(_1);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000251")]
	private sealed class _003CWatch_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400180E")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x400180F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4001810")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public EpicRoom _003C_003E4__this;

		[Token(Token = "0x4001811")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private _003C_003Ec__DisplayClass16_0 _003C_003E8__1;

		[Token(Token = "0x4001812")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private float _003Cnext_003E5__2;

		[Token(Token = "0x4001813")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private string _003Croom_003E5__3;

		[Token(Token = "0x4001814")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
		private string _003Cknown_003E5__4;

		[Token(Token = "0x17000274")]
		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x60012FF")]
			[Address(RVA = "0x1A735B0", Offset = "0x1A6F5B0", Length = "0x8")]
			get
			{
				return _003C_003E2__current;
			}
		}

		[Token(Token = "0x17000275")]
		object IEnumerator.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x6001301")]
			[Address(RVA = "0x1A735F0", Offset = "0x1A6F5F0", Length = "0x8")]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x60012FC")]
		[Address(RVA = "0x1A70E9C", Offset = "0x1A6CE9C", Length = "0x28")]
		public _003CWatch_003Ed__16(int _1)
		{
			_003C_003E1__state = _1;
		}

		[DebuggerHidden]
		[Token(Token = "0x60012FD")]
		[Address(RVA = "0x1A73028", Offset = "0x1A6F028", Length = "0x4")]
		void IDisposable.Dispose()
		{
		}

		[Token(Token = "0x60012FE")]
		[Address(RVA = "0x1A7302C", Offset = "0x1A6F02C", Length = "0x524")]
		private bool MoveNext()
		{
			int num6;
			object obj43;
			object obj4;
			object obj5;
			float num4 = default;
			double num2 = default;
			if (_003C_003E1__state != 2)
			{
				if (_003C_003E1__state != 1)
				{
					bool flag = _003C_003E1__state == 0;
					object obj = !flag;
					if (obj == null)
					{
						// not recovered: Unmanaged memory load: [3CD4A78]
						object obj2 = 0;
						_003C_003E1__state = -1;
						_003Cnext_003E5__2 = 0f;
						object obj3 = this + 56;
						obj3 = obj2;
						// not recovered: Method not found @1833880
						obj4 = obj2;
						obj5 = this + 64;
						obj5 = obj2;
						goto IL_07fa;
					}
					return false;
				}
				_003C_003E1__state = -1;
				EpicRoom epicRoom = _003C_003E4__this;
				if (!Guard.LoggedIn)
				{
					goto IL_072b;
				}
				if ((object)_003C_003E4__this != null)
				{
					bool flag2 = epicRoom.watcher == 0;
					object obj6 = !flag2;
					if (obj6 == null)
					{
						_003C_003E4__this.WatchPeers();
					}
					// not recovered: Unmanaged memory load: [3CD88E8]
					object obj7 = 0;
					object obj8 = obj7;
					// not recovered: Unmanaged memory load: [v393 @ X0_v33+98]
					object obj9 = 0;
					// not recovered: Unmanaged memory load: [3CD4A78]
					object obj10 = 0;
					bool flag3 = (string)obj9 == (string)obj10;
					bool flag4 = !flag3;
					object obj11 = !flag4;
					object obj12 = 0;
					if (obj11 != null)
					{
						goto IL_072b;
					}
					List<ProductUserId> list = ReadMembers(out var _);
					// not recovered: Unmanaged memory load: [3CD8918]
					object obj13 = 0;
					object obj14 = obj13;
					// not recovered: Unmanaged memory load: [v433 @ X8_v23+98]
					object obj15 = 0;
					// not recovered: Unmanaged memory load: [v435 @ X8_v24+10]
					Func<System.__Canon, System.__Canon> selector = (Func<System.__Canon, System.__Canon>)0;
					// not recovered: Unmanaged memory load: [v435 @ X8_v24+10]
					bool flag5 = (nint)0 == 0;
					object obj16 = !flag5;
					if (obj16 == null)
					{
						// not recovered: Unmanaged memory load: [3CD8A20]
						object obj17 = 0;
						object obj18 = default;
						Func<System.__Canon, System.__Canon> func = new Func<System.__Canon, System.__Canon>(obj15, (IntPtr)obj18);
						// not recovered: Unmanaged memory load: [3CD8A28]
						obj18 = 0;
						object obj19 = obj13;
						// not recovered: Unmanaged memory load: [v492 @ X8_v55+98]
						object obj20 = 0;
						// not recovered: Unmanaged memory load: [v492 @ X8_v55+98]
						object obj21 = (nint)0 + (nint)16;
						// not recovered: Method not found @1833880
						selector = func;
						object obj22 = 0;
					}
					IEnumerable<System.__Canon> source = ((IEnumerable<System.__Canon>)list).Select(selector);
					object obj23 = obj13;
					// not recovered: Unmanaged memory load: [v483 @ X8_v28+98]
					object obj24 = 0;
					// not recovered: Unmanaged memory load: [v485 @ X8_v29+18]
					Func<System.__Canon, System.__Canon> keySelector = (Func<System.__Canon, System.__Canon>)0;
					// not recovered: Unmanaged memory load: [v485 @ X8_v29+18]
					bool flag6 = (nint)0 == 0;
					object obj25 = !flag6;
					if (obj25 == null)
					{
						// not recovered: Unmanaged memory load: [3CD8A18]
						object obj26 = 0;
						object obj27 = default;
						Func<System.__Canon, System.__Canon> func2 = new Func<System.__Canon, System.__Canon>(obj24, (IntPtr)obj27);
						// not recovered: Unmanaged memory load: [3CD8A30]
						obj27 = 0;
						object obj28 = obj13;
						// not recovered: Unmanaged memory load: [v528 @ X8_v51+98]
						object obj29 = 0;
						// not recovered: Unmanaged memory load: [v528 @ X8_v51+98]
						object obj30 = (nint)0 + (nint)24;
						// not recovered: Method not found @1833880
						object obj22 = 0;
						keySelector = func2;
					}
					IOrderedEnumerable<System.__Canon> source2 = source.OrderBy(keySelector);
					System.__Canon[] array = source2.ToArray();
					// not recovered: Unmanaged memory load: [3CD8A50]
					object separator = 0;
					string text = string.Join((string)separator, (string[])(object)array);
					object obj31 = obj7;
					// not recovered: Unmanaged memory load: [v537 @ X8_v38+98]
					object obj32 = 0;
					object obj33 = this + 56;
					bool flag7 = (string)obj33 == (string)obj32;
					bool flag8 = !flag7;
					double num = num2;
					float num3 = num4;
					object obj34 = 0;
					if (!flag8)
					{
						bool flag9 = text == _003Cknown_003E5__4;
						bool flag10 = !flag9;
						num = num2;
						num3 = num4;
						obj34 = 0;
						if (!flag10)
						{
							num3 = Time.realtimeSinceStartup;
							num = _003Cnext_003E5__2;
							bool flag11 = num3 < _003Cnext_003E5__2;
							obj34 = 0;
							num2 = _003Cnext_003E5__2;
							num4 = num3;
							obj12 = 0;
							if (flag11)
							{
								goto IL_072b;
							}
						}
					}
					object obj35 = obj7;
					// not recovered: Unmanaged memory load: [v553 @ X8_v40+98]
					object obj36 = 0;
					_003Croom_003E5__3 = (string)obj36;
					// not recovered: Method not found @1833880
					object obj37 = this + 64;
					obj37 = text;
					// not recovered: Method not found @1833880
					float realtimeSinceStartup = Time.realtimeSinceStartup;
					float num5 = realtimeSinceStartup + epicRoom.checkSeconds;
					Task<bool> task = _003C_003E4__this.CheckAll(list, (string[])(object)array, _);
					// not recovered: Unmanaged memory load: [v98 @ X24_v10-18]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v98 @ X24_v10-18]
						object obj38 = (nint)0 + (nint)16;
						obj38 = task;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CD8A10]
						object obj39 = 0;
						object obj40 = default;
						Func<bool> predicate = new Func<bool>(_003C_003E8__1, (IntPtr)obj40);
						// not recovered: Unmanaged memory load: [3CD8A38]
						obj40 = 0;
						// not recovered: Unmanaged memory load: [3CD8A48]
						object obj41 = 0;
						WaitUntil waitUntil = new WaitUntil(predicate);
						object obj42 = this + 24;
						obj42 = waitUntil;
						// not recovered: Method not found @1833880
						num6 = 2;
						goto IL_08bb;
					}
				}
			}
			else
			{
				obj43 = this + 40;
				object obj44 = obj43;
				long num7 = 4294967295L;
				if (obj43 != null)
				{
					// not recovered: Unmanaged memory load: [v73 @ X8_v12+10]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v73 @ X8_v12+10]
						TaskStatus status = ((Task)0).Status;
						if (status != TaskStatus.RanToCompletion)
						{
							goto IL_06f2;
						}
						object obj45 = obj43;
						if (obj43 != null)
						{
							// not recovered: Unmanaged memory load: [v156 @ X8_v15+10]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v156 @ X8_v15+10]
								bool result = ((Task<bool>)0).Result;
								bool flag12 = !result;
								object obj46 = !flag12;
								if (obj46 == null)
								{
									goto IL_06f2;
								}
								goto IL_08d3;
							}
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
			IL_08d3:
			obj43 = 0;
			obj4 = 0;
			obj5 = obj43;
			goto IL_07fa;
			IL_06f2:
			float realtimeSinceStartup2 = Time.realtimeSinceStartup;
			num4 = realtimeSinceStartup2 + 5f;
			_003Cnext_003E5__2 = num4;
			num2 = 5.0;
			goto IL_08d3;
			IL_08bb:
			_003C_003E1__state = num6;
			return true;
			IL_07fa:
			// not recovered: Method not found @1833880
			goto IL_072b;
			IL_072b:
			// not recovered: Unmanaged memory load: [3CD8A40]
			object obj47 = 0;
			// not recovered: Unmanaged memory load: [3CD51C0]
			object obj48 = 0;
			object obj49 = new object();
			object obj50 = this + 40;
			obj50 = obj49;
			// not recovered: Method not found @1833880
			WaitForSecondsRealtime waitForSecondsRealtime = new WaitForSecondsRealtime(1f);
			object obj51 = this + 24;
			obj51 = waitForSecondsRealtime;
			// not recovered: Method not found @1833880
			num6 = 1;
			goto IL_08bb;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001300")]
		[Address(RVA = "0x1A735B8", Offset = "0x1A6F5B8", Length = "0x38")]
		void IEnumerator.Reset()
		{
			// not recovered: Method not found @18338E0
			NotSupportedException ex = new NotSupportedException();
			// not recovered: Method not found @18338E0
			throw new ArgumentNullException();
		}
	}

	[Token(Token = "0x40017EC")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
	public float checkSeconds;

	[Token(Token = "0x40017ED")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x24")]
	public bool leaveUnsafe;

	[Token(Token = "0x40017EE")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
	public PlayerEvent onUntrusted;

	[Token(Token = "0x40017EF")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
	public UnityEvent onUnsafeRoom;

	[Token(Token = "0x40017F0")]
	private const float RetrySeconds = 5f;

	[Token(Token = "0x40017F1")]
	private static string lobby;

	[Token(Token = "0x40017F2")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
	private readonly HashSet<string> warned;

	[Token(Token = "0x40017F3")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
	private ulong watcher;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x60012DA")]
	[Address(RVA = "0x1A7070C", Offset = "0x1A6C70C", Length = "0x78")]
	private static void Clear()
	{
		// not recovered: Unmanaged memory load: [3CD88E8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v45 @ X0_v3+98]
		object obj4 = 0;
		obj4 = obj3;
		object obj5 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60012DB")]
	[Address(RVA = "0x1A70784", Offset = "0x1A6C784", Length = "0x100")]
	public static void Enter(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD88F0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CD88E8]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v67 @ X0_v6+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v67 @ X0_v6+98]
		object obj5 = (nint)0 + (nint)168;
		// not recovered: Method not found @1833880
		object obj6 = obj3;
		// not recovered: Unmanaged memory load: [v81 @ X0_v10+98]
		object obj7 = 0;
		obj7 = _1;
		object obj8 = obj3;
		// not recovered: Method not found @1833880
		RpcGuard.Expect();
	}

	[Token(Token = "0x60012DC")]
	[Address(RVA = "0x1A708E4", Offset = "0x1A6C8E4", Length = "0x114")]
	public static void Leave()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD88F0]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [3CD88E8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v72 @ X0_v6+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v72 @ X0_v6+98]
		object obj6 = (nint)0 + (nint)168;
		// not recovered: Method not found @1833880
		object obj7 = obj4;
		// not recovered: Unmanaged memory load: [v86 @ X0_v10+98]
		object obj8 = 0;
		obj8 = obj;
		object obj9 = obj4;
		// not recovered: Method not found @1833880
		RpcGuard.Reset();
	}

	[AsyncStateMachine(typeof(_003CCheck_003Ed__12))]
	[Token(Token = "0x60012DD")]
	[Address(RVA = "0x1A70A84", Offset = "0x1A6CA84", Length = "0xDC")]
	public unsafe static Task<bool> Check(ProductUserId _1)
	{
		// not recovered: Method not found @22DEB64
		_003CCheck_003Ed__12 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<bool>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<bool>)((nint)(&stateMachine) | (nint)8);
		return ((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder2)->Task;
	}

	[Token(Token = "0x60012DE")]
	[Address(RVA = "0x1A70B60", Offset = "0x1A6CB60", Length = "0x28")]
	private void OnEnable()
	{
		IEnumerator routine = Watch();
		Coroutine coroutine = StartCoroutine(routine);
	}

	[Token(Token = "0x60012DF")]
	[Address(RVA = "0x1A70BF4", Offset = "0x1A6CBF4", Length = "0x84")]
	private void OnDisable()
	{
		if (watcher != 0)
		{
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			instance.GetEOSP2PInterface()?.RemoveNotifyPeerConnectionRequest(watcher);
		}
		watcher = 0uL;
	}

	[Token(Token = "0x60012E0")]
	[Address(RVA = "0x1A70C78", Offset = "0x1A6CC78", Length = "0x224")]
	private unsafe static void LeaveLobby()
	{
		// not recovered: Unmanaged memory load: [3CD88E8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v50 @ X0_v3+98]
		object obj4 = 0;
		bool flag = (string)obj4 == (string)obj3;
		bool flag2 = !flag;
		object obj5 = !flag2;
		if (obj5 == null)
		{
			object obj6 = obj;
			// not recovered: Unmanaged memory load: [v68 @ X9_v2+98]
			object obj7 = 0;
			Utf8String utf8String = (string)obj7;
			object obj9 = default;
			object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 8));
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD8748]
			object obj10 = 0;
			object obj11 = obj10;
			// not recovered: Unmanaged memory load: [v177 @ X8_v14+98]
			object obj12 = 0;
			// not recovered: Method not found @1833880
			Leave();
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			LobbyInterface eOSLobbyInterface = instance.GetEOSLobbyInterface();
			// not recovered: Unmanaged memory load: [3CD8918]
			object obj13 = 0;
			object obj14 = obj13;
			// not recovered: Unmanaged memory load: [v205 @ X8_v19+98]
			object obj15 = 0;
			// not recovered: Unmanaged memory load: [v207 @ X8_v20+8]
			OnLeaveLobbyCallback completionDelegate = (OnLeaveLobbyCallback)0;
			// not recovered: Unmanaged memory load: [v207 @ X8_v20+8]
			bool flag3 = (nint)0 == 0;
			object obj16 = !flag3;
			if (obj16 == null)
			{
				// not recovered: Unmanaged memory load: [3CD8908]
				object obj17 = 0;
				object obj18 = default;
				OnLeaveLobbyCallback onLeaveLobbyCallback = new OnLeaveLobbyCallback(obj15, (IntPtr)obj18);
				// not recovered: Unmanaged memory load: [3CD8910]
				obj18 = 0;
				object obj19 = obj13;
				// not recovered: Unmanaged memory load: [v226 @ X8_v24+98]
				object obj20 = 0;
				// not recovered: Unmanaged memory load: [v226 @ X8_v24+98]
				object obj21 = (nint)0 + (nint)8;
				// not recovered: Method not found @1833880
				completionDelegate = onLeaveLobbyCallback;
			}
			LeaveLobbyOptions options = default;
			eOSLobbyInterface.LeaveLobby(ref options, null, completionDelegate);
		}
	}

	[IteratorStateMachine(typeof(_003CWatch_003Ed__16))]
	[Token(Token = "0x60012E1")]
	[Address(RVA = "0x1A70B88", Offset = "0x1A6CB88", Length = "0x6C")]
	private IEnumerator Watch()
	{
		// not recovered: Unmanaged memory load: [3CD8900]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x60012E2")]
	[Address(RVA = "0x1A70EC4", Offset = "0x1A6CEC4", Length = "0x13C")]
	private void WatchPeers()
	{
		// not recovered: Unmanaged memory load: [3CD8748]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v60 @ X8_v7+98]
		object obj3 = 0;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8928]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD8920]
		object obj5 = 0;
		P2PInterface eOSP2PInterface = instance.GetEOSP2PInterface();
		OnIncomingConnectionRequestCallback connectionRequestHandler = new OnIncomingConnectionRequestCallback(this, (IntPtr)obj5);
		AddNotifyPeerConnectionRequestOptions options = default;
		ulong num = eOSP2PInterface.AddNotifyPeerConnectionRequest(ref options, null, connectionRequestHandler);
		watcher = num;
	}

	[AsyncStateMachine(typeof(_003CCheckPeer_003Ed__18))]
	[Token(Token = "0x60012E3")]
	[Address(RVA = "0x1A71000", Offset = "0x1A6D000", Length = "0x80")]
	private unsafe void CheckPeer(ProductUserId _1)
	{
		AsyncVoidMethodBuilder asyncVoidMethodBuilder = AsyncVoidMethodBuilder.Create();
		_003CCheckPeer_003Ed__18 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 40));
		// not recovered: Method not found @1833880
		AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->Start(ref stateMachine);
	}

	[Token(Token = "0x60012E4")]
	[Address(RVA = "0x1A71080", Offset = "0x1A6D080", Length = "0xFC")]
	private unsafe static void Close(ProductUserId _1)
	{
		// not recovered: Unmanaged memory load: [3CD8748]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v57 @ X8_v7+98]
		object obj3 = 0;
		// not recovered: Method not found @1833880
		object obj5 = default;
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 8));
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		P2PInterface eOSP2PInterface = instance.GetEOSP2PInterface();
		CloseConnectionOptions options = default;
		Result result = eOSP2PInterface.CloseConnection(ref options);
	}

	[Token(Token = "0x60012E5")]
	[Address(RVA = "0x1A7117C", Offset = "0x1A6D17C", Length = "0x32C")]
	private unsafe static List<ProductUserId> ReadMembers(out ProductUserId _1)
	{
		// not recovered: Unmanaged memory load: [3CD8930]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD88E8]
		object obj2 = 0;
		List<System.__Canon> list = new List<System.__Canon>();
		ref ProductUserId reference = ref *(ProductUserId*)null;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD8748]
		object obj3 = 0;
		object obj4 = obj2;
		object obj5 = obj3;
		// not recovered: Unmanaged memory load: [v90 @ X8_v7+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v92 @ X8_v8+8]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v101 @ X0_v8+98]
		System.__Canon _Canon = (System.__Canon)0;
		// not recovered: Unmanaged memory load: [3CD8778]
		string text = (string)0;
		Utf8String utf8String = (string)(object)_Canon;
		// not recovered: Method not found @1833880
		CopyLobbyDetailsHandleOptions copyLobbyDetailsHandleOptions = default;
		object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref copyLobbyDetailsHandleOptions, 8));
		// not recovered: Method not found @1833880
		nint num = (nint)text;
		// not recovered: Unmanaged memory load: [v128 @ X0_v16 (Il2CppClass<System.String>)+DC]
		System.__Canon[] array = (System.__Canon[])0;
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		LobbyDetails outLobbyDetailsHandle;
		if (instance != null)
		{
			LobbyInterface eOSLobbyInterface = instance.GetEOSLobbyInterface();
			if ((object)eOSLobbyInterface != null)
			{
				CopyLobbyDetailsHandleOptions options = default;
				Result result = eOSLobbyInterface.CopyLobbyDetailsHandle(ref options, out outLobbyDetailsHandle);
				bool flag = result == Result.Success;
				object obj9 = !flag;
				if (obj9 == null)
				{
					bool flag2 = outLobbyDetailsHandle == null;
					bool flag3 = !flag2;
					object obj10 = !flag3;
					if (obj10 == null)
					{
						if ((object)outLobbyDetailsHandle != null)
						{
							LobbyDetailsGetLobbyOwnerOptions options2 = default;
							ProductUserId lobbyOwner = outLobbyDetailsHandle.GetLobbyOwner(ref options2);
							reference = ref *(ProductUserId*)lobbyOwner;
							// not recovered: Method not found @1833880
							if ((object)outLobbyDetailsHandle != null)
							{
								LobbyDetailsGetMemberCountOptions options3 = default;
								uint memberCount = outLobbyDetailsHandle.GetMemberCount(ref options3);
								if (memberCount == 0)
								{
									goto IL_0444;
								}
								// not recovered: Unmanaged memory load: [3CD8940]
								object obj11 = 0;
								LobbyDetailsGetMemberByIndexOptions lobbyDetailsGetMemberByIndexOptions = (LobbyDetailsGetMemberByIndexOptions)0;
								LobbyDetailsGetMemberByIndexOptions options4 = default;
								string text2 = default;
								string text3 = default;
								while ((object)outLobbyDetailsHandle != null)
								{
									ProductUserId memberByIndex = outLobbyDetailsHandle.GetMemberByIndex(ref options4);
									if (memberByIndex != null)
									{
										if ((object)memberByIndex == null)
										{
											break;
										}
										nint num2 = (nint)memberByIndex;
										// not recovered: Indirect call: [v250 @ X8_v17 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
										// not recovered: Unmanaged memory load: [v92 @ X8_v8+8]
										if ((nint)0 == 0)
										{
											break;
										}
										array = (System.__Canon[])obj7;
										_Canon = array[40];
										// not recovered: Indirect call: v403[40] (should have been resolved before IL gen)
										if (text2 != text3)
										{
											if (list == null)
											{
												break;
											}
											array = list._items;
											_Canon = (System.__Canon)obj11;
											int version = list._version + 1;
											list._version = version;
											if (list._items == null)
											{
												break;
											}
											bool flag4 = list._size < array.Length;
											object obj12 = !flag4;
											if (obj12 == null)
											{
												int size = list._size + 1;
												list._size = size;
												_Canon = (System.__Canon)array.Length;
												bool flag5 = list._size < array.Length;
												object obj13 = !flag5;
												if (obj13 != null)
												{
													goto IL_0482;
												}
												object obj14 = array + list._size;
												object obj15 = obj14 + 32;
												obj15 = memberByIndex;
												// not recovered: Method not found @1833880
											}
											else
											{
												// not recovered: Unmanaged memory load: [v395 @ X9_v8 (System.__Canon)+38]
												array = (System.__Canon[])0;
												list.AddWithResize((System.__Canon)(object)memberByIndex);
											}
										}
									}
									lobbyDetailsGetMemberByIndexOptions = (LobbyDetailsGetMemberByIndexOptions)(lobbyDetailsGetMemberByIndexOptions + 1);
									if ((object)memberCount != (object)lobbyDetailsGetMemberByIndexOptions)
									{
										continue;
									}
									goto IL_0444;
								}
							}
						}
						goto IL_0474;
					}
				}
				goto IL_046f;
			}
		}
		goto IL_0474;
		IL_046f:
		return (List<ProductUserId>)(object)list;
		IL_0444:
		if ((object)outLobbyDetailsHandle != null)
		{
			outLobbyDetailsHandle.Release();
			goto IL_046f;
		}
		goto IL_0474;
		IL_0482:
		return (List<ProductUserId>)(object)new IndexOutOfRangeException();
		IL_0474:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0482;
	}

	[AsyncStateMachine(typeof(_003CCheckAll_003Ed__21))]
	[Token(Token = "0x60012E6")]
	[Address(RVA = "0x1A714A8", Offset = "0x1A6D4A8", Length = "0x12C")]
	private unsafe Task<bool> CheckAll(List<ProductUserId> _1, string[] _2, ProductUserId _3)
	{
		// not recovered: Method not found @22DEB64
		_003CCheckAll_003Ed__21 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 48));
		// not recovered: Method not found @1833880
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 56));
		// not recovered: Method not found @1833880
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 64));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<bool>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<bool>)((nint)(&stateMachine) | (nint)8);
		return ((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder2)->Task;
	}

	[Token(Token = "0x60012E7")]
	[Address(RVA = "0x1A715D4", Offset = "0x1A6D5D4", Length = "0x30C")]
	private unsafe void Remove(ProductUserId _1, ProductUserId _2)
	{
		// not recovered: Unmanaged memory load: [3CD88E8]
		object obj = 0;
		Close(_1);
		// not recovered: Unmanaged memory load: [3CD8748]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v84 @ X8_v8+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v85 @ X8_v9+8]
		object obj5 = 0;
		bool flag = _2 != null;
		bool flag2 = !flag;
		IntPtr intPtr = default;
		OnKickMemberCallback onKickMemberCallback = (OnKickMemberCallback)(nint)intPtr;
		object obj6 = null;
		if (!flag2)
		{
			nint num = (nint)_2;
			// not recovered: Indirect call: [v145 @ X8_v19 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
			object obj7 = obj5;
			// not recovered: Indirect call: [v133 @ X8_v20+160] (should have been resolved before IL gen)
			string text = default;
			string text2 = default;
			bool flag3 = text == text2;
			bool flag4 = !flag3;
			onKickMemberCallback = (OnKickMemberCallback)(nint)intPtr;
			obj6 = null;
			if (!flag4)
			{
				object obj8 = obj;
				// not recovered: Unmanaged memory load: [v245 @ X9_v8+98]
				object obj9 = 0;
				Utf8String utf8String = (string)obj9;
				// not recovered: Method not found @1833880
				KickMemberOptions kickMemberOptions = default;
				object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref kickMemberOptions, 8));
				// not recovered: Method not found @1833880
				object obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref kickMemberOptions, 16));
				// not recovered: Method not found @1833880
				EOSManager.EOSSingleton instance = EOSManager.Instance;
				LobbyInterface eOSLobbyInterface = instance.GetEOSLobbyInterface();
				// not recovered: Unmanaged memory load: [3CD8918]
				object obj12 = 0;
				object obj13 = obj12;
				// not recovered: Unmanaged memory load: [v294 @ X8_v28+98]
				object obj14 = 0;
				// not recovered: Unmanaged memory load: [v296 @ X8_v29+20]
				OnKickMemberCallback onKickMemberCallback2 = (OnKickMemberCallback)0;
				// not recovered: Unmanaged memory load: [v296 @ X8_v29+20]
				bool flag5 = (nint)0 == 0;
				object obj15 = !flag5;
				if (obj15 == null)
				{
					// not recovered: Unmanaged memory load: [3CD8948]
					object obj16 = 0;
					object obj17 = default;
					OnKickMemberCallback onKickMemberCallback3 = new OnKickMemberCallback(obj14, (IntPtr)obj17);
					// not recovered: Unmanaged memory load: [3CD8950]
					obj17 = 0;
					object obj18 = obj12;
					// not recovered: Unmanaged memory load: [v315 @ X8_v33+98]
					object obj19 = 0;
					// not recovered: Unmanaged memory load: [v315 @ X8_v33+98]
					object obj20 = (nint)0 + (nint)32;
					// not recovered: Method not found @1833880
					onKickMemberCallback2 = onKickMemberCallback3;
				}
				KickMemberOptions options = default;
				eOSLobbyInterface.KickMember(ref options, null, onKickMemberCallback2);
				onKickMemberCallback = onKickMemberCallback2;
				obj6 = null;
			}
		}
		nint num2 = (nint)_1;
		// not recovered: Indirect call: [v186 @ X8_v12 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [3CD7D38]
		object obj21 = 0;
		System.__Canon item = default;
		if (((HashSet<System.__Canon>)(object)warned).Add(item))
		{
			nint num3 = (nint)_1;
			// not recovered: Indirect call: [v187 @ X8_v16 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
			System.__Canon arg = default;
			((UnityEvent<System.__Canon>)(object)onUntrusted).Invoke(arg);
		}
	}

	[Token(Token = "0x60012E8")]
	[Address(RVA = "0x1A718E0", Offset = "0x1A6D8E0", Length = "0x110")]
	public EpicRoom()
	{
		// not recovered: Unmanaged memory load: [3CD8960]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8968]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD7DD0]
		object obj3 = 0;
		checkSeconds = 60f;
		leaveUnsafe = true;
		object obj4 = null;
		// not recovered: Method not found @23F7A14
		object obj5 = this + 40;
		obj5 = obj4;
		// not recovered: Method not found @1833880
		UnityEvent unityEvent = new UnityEvent();
		object obj6 = this + 48;
		obj6 = unityEvent;
		// not recovered: Method not found @1833880
		HashSet<System.__Canon> hashSet = new HashSet<System.__Canon>();
		object obj7 = this + 56;
		obj7 = hashSet;
		// not recovered: Method not found @1833880
		base._002Ector();
	}

	[Token(Token = "0x60012E9")]
	[Address(RVA = "0x1A719F8", Offset = "0x1A6D9F8", Length = "0x68")]
	static EpicRoom()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD88E8]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v40 @ X8_v3+98]
		object obj4 = 0;
		obj4 = obj;
		object obj5 = obj2;
		// not recovered: Method not found @1833880
	}
}
