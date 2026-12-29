using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Epic.OnlineServices;
using Epic.OnlineServices.Platform;
using Epic.OnlineServices.Stats;
using PlayEveryWare.EpicOnlineServices.Samples;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000008")]
public class StatsService : EOSService
{
	[CompilerGenerated]
	[Token(Token = "0x200000A")]
	private sealed class _003C_003Ec__DisplayClass11_0
	{
		[Token(Token = "0x4000019")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public List<Stat> playerStats;

		[Token(Token = "0x6000030")]
		[Address(RVA = "0x1BEF584", Offset = "0x1BEB584", Length = "0x8")]
		public _003C_003Ec__DisplayClass11_0()
		{
		}

		[Token(Token = "0x6000031")]
		[Address(RVA = "0x1BEF58C", Offset = "0x1BEB58C", Length = "0x8")]
		internal List<Stat> _003CRefreshPlayerStatsAsync_003Eb__0(ProductUserId id, List<Stat> previousStats)
		{
			return playerStats;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x200000D")]
	private struct _003CInternalRefreshAsync_003Ed__10 : IAsyncStateMachine
	{
		[Token(Token = "0x400001D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400001E")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x400001F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public StatsService _003C_003E4__this;

		[Token(Token = "0x4000020")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x6000036")]
		[Address(RVA = "0x1BEF738", Offset = "0x1BEB738", Length = "0x640")]
		private unsafe void MoveNext()
		{
			StatsService statsService = _003C_003E4__this;
			List<System.__Canon> list;
			bool flag2 = default;
			System.__Canon _Canon;
			if (_003C_003E1__state != 0)
			{
				// not recovered: Unmanaged memory load: [3CE2048]
				object obj = 0;
				list = new List<System.__Canon>();
				// not recovered: Unmanaged memory load: [3CE2040]
				object obj2 = 0;
				_Canon = (System.__Canon)obj2;
				if (_003C_003E4__this == null)
				{
					goto IL_07ef;
				}
				if (statsService._playerStats == null)
				{
					goto IL_07fd;
				}
				// not recovered: Unmanaged memory load: [3CE2030]
				object obj3 = 0;
				_Canon = (System.__Canon)obj3;
				ICollection<System.__Canon> keys = ((ConcurrentDictionary<System.__Canon, System.__Canon>)(object)statsService._playerStats).Keys;
				if (keys == null)
				{
					goto IL_080b;
				}
				nint num = (nint)keys;
				// not recovered: Unmanaged memory load: [3CD89B0]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [v384 @ X8_v33 (Il2CppClass<System.Collections.Generic.ICollection`1<System.__Canon>>)+126]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v384 @ X8_v33 (Il2CppClass<System.Collections.Generic.ICollection`1<System.__Canon>>)+126]
				if ((nint)0 == 0)
				{
					goto IL_0178;
				}
				// not recovered: Unmanaged memory load: [v384 @ X8_v33 (Il2CppClass<System.Collections.Generic.ICollection`1<System.__Canon>>)+90]
				object obj6 = (nint)0 + (nint)8;
				bool flag = flag2;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v552 @ X10_v46-8]
					if (0 == (nint)obj4)
					{
						break;
					}
					obj5--;
					obj6 += 16;
					flag2 = (nint)obj5 != 1;
					flag = flag2;
					if (flag2)
					{
						continue;
					}
					goto IL_0178;
				}
				object obj7 = num + obj6;
				object obj8 = obj7 + 304;
				flag2 = flag;
				goto IL_09e0;
			}
			_003C_003Eu__1 = (TaskAwaiter)0;
			_003C_003E1__state = -1;
			TaskAwaiter taskAwaiter = _003C_003Eu__1;
			taskAwaiter.GetResult();
			bool flag3 = _003C_003E4__this == null;
			_Canon = null;
			if (!flag3)
			{
				ServiceUpdatedEventHandler serviceUpdatedEventHandler = ((EOSService)statsService).Updated;
				if (((EOSService)statsService).Updated != null)
				{
					// not recovered: Indirect call: v206.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
				}
				_003C_003E1__state = -2;
				AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetResult();
				return;
			}
			goto IL_0836;
			IL_07fd:
			NullReferenceException ex = new NullReferenceException();
			goto IL_080b;
			IL_0b44:
			// not recovered: Unmanaged memory load: [v1008 @ X0_v70+8]
			_Canon = (System.__Canon)0;
			// not recovered: Indirect call: [v1008 @ X0_v70] (should have been resolved before IL gen)
			goto IL_0819;
			IL_055f:
			throw new NullReferenceException();
			IL_0836:
			NullReferenceException ex2 = new NullReferenceException();
			NullReferenceException ex3 = new NullReferenceException();
			bool flag4 = (nint)_Canon != 1;
			NullReferenceException ex4 = ex3;
			object obj19 = default;
			if (!flag4)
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
					AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Method not found @18338E0
					// not recovered: Unmanaged memory load: [v790 @ X20_v7+v508 @ X22_v2*8]
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj18 = obj11;
				_Canon = (System.__Canon)(61775872 + 568);
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				obj19 = 0;
				NullReferenceException ex5 = default;
				ex4 = ex5;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_063b:
			// not recovered: Method not found @186D9C8
			obj19 = 0;
			goto IL_0b44;
			IL_0178:
			// not recovered: Method not found @186D9C8
			obj19 = 0;
			goto IL_09e0;
			IL_09e0:
			// not recovered: Unmanaged memory load: [v626 @ X0_v49+8]
			_Canon = (System.__Canon)0;
			// not recovered: Indirect call: [v626 @ X0_v49] (should have been resolved before IL gen)
			object obj20 = default;
			if (obj20 == null)
			{
				goto IL_055f;
			}
			// not recovered: Unmanaged memory load: [3CD4D10]
			object obj21 = 0;
			// not recovered: Unmanaged memory load: [3CD89B8]
			object obj22 = 0;
			// not recovered: Unmanaged memory load: [3CE2038]
			object obj23 = 0;
			object obj24 = obj19;
			object obj25 = obj20;
			ProductUserId productUserId = default;
			object obj39 = default;
			while (true)
			{
				object obj26 = obj25;
				// not recovered: Unmanaged memory load: [v715 @ X8_v56+126]
				object obj27 = 0;
				// not recovered: Unmanaged memory load: [v715 @ X8_v56+126]
				if ((nint)0 == 0)
				{
					goto IL_028d;
				}
				// not recovered: Unmanaged memory load: [v715 @ X8_v56+90]
				object obj28 = (nint)0 + (nint)8;
				bool flag5 = flag2;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v807 @ X10_v41-8]
					if (0 == (nint)obj21)
					{
						break;
					}
					obj27--;
					obj28 += 16;
					flag2 = (nint)obj27 != 1;
					flag5 = flag2;
					if (flag2)
					{
						continue;
					}
					goto IL_028d;
				}
				object obj29 = obj26 + obj28;
				object obj30 = obj29 + 304;
				obj19 = obj24;
				flag2 = flag5;
				goto IL_0a3b;
				IL_0396:
				// not recovered: Method not found @186D9C8
				obj19 = 0;
				goto IL_0aa4;
				IL_0aa4:
				// not recovered: Indirect call: [v1041 @ X0_v86] (should have been resolved before IL gen)
				Task task = _003C_003E4__this.RefreshPlayerStatsAsync(productUserId);
				if (list != null)
				{
					System.__Canon[] items = list._items;
					object obj31 = obj23;
					int version = list._version + 1;
					list._version = version;
					if (list._items != null)
					{
						bool flag6 = list._size < items.Length;
						object obj32 = !flag6;
						if (obj32 == null)
						{
							int size = list._size + 1;
							list._size = size;
							bool flag7 = list._size < items.Length;
							object obj33 = !flag7;
							_Canon = (System.__Canon)(object)task;
							if (obj33 != null)
							{
								goto IL_07e1;
							}
							object obj34 = list._items + list._size;
							object obj35 = obj34 + 32;
							obj35 = task;
							// not recovered: Method not found @1833880
						}
						else
						{
							// not recovered: Unmanaged memory load: [v1055 @ X9_v36+38]
							object obj36 = 0;
							// not recovered: Unmanaged memory load: [v1074 @ X8_v67+58]
							obj19 = 0;
							list.AddWithResize((System.__Canon)(object)task);
						}
						bool flag8 = obj20 == null;
						object obj37 = !flag8;
						_Canon = (System.__Canon)(object)task;
						obj24 = obj19;
						obj25 = obj20;
						if (obj37 != null)
						{
							continue;
						}
						goto IL_055f;
					}
				}
				NullReferenceException ex6 = new NullReferenceException();
				_Canon = (System.__Canon)(object)task;
				goto IL_07d3;
				IL_07e1:
				IndexOutOfRangeException ex7 = new IndexOutOfRangeException();
				goto IL_07ef;
				IL_028d:
				// not recovered: Method not found @186D9C8
				obj19 = 0;
				goto IL_0a3b;
				IL_0a3b:
				// not recovered: Unmanaged memory load: [v850 @ X0_v79+8]
				_Canon = (System.__Canon)0;
				// not recovered: Indirect call: [v850 @ X0_v79] (should have been resolved before IL gen)
				object obj38 = obj39 & 1;
				if (obj38 == null)
				{
					break;
				}
				if (obj20 == null)
				{
					goto IL_07d3;
				}
				object obj40 = obj20;
				// not recovered: Unmanaged memory load: [v897 @ X8_v61+126]
				object obj41 = 0;
				// not recovered: Unmanaged memory load: [v897 @ X8_v61+126]
				if ((nint)0 == 0)
				{
					goto IL_0396;
				}
				// not recovered: Unmanaged memory load: [v897 @ X8_v61+90]
				object obj42 = (nint)0 + (nint)8;
				bool flag9 = flag2;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v1025 @ X10_v36-8]
					if (0 == (nint)obj22)
					{
						break;
					}
					obj41--;
					obj42 += 16;
					flag2 = (nint)obj41 != 1;
					flag9 = flag2;
					if (flag2)
					{
						continue;
					}
					goto IL_0396;
				}
				object obj43 = obj40 + obj42;
				object obj44 = obj43 + 304;
				flag2 = flag9;
				goto IL_0aa4;
				IL_07d3:
				NullReferenceException ex8 = new NullReferenceException();
				goto IL_07e1;
			}
			int num2 = default;
			object obj45 = (object)(&num2);
			object obj46 = obj45 & 0x80000000L;
			if (obj46 != null)
			{
				object obj48 = default;
				object obj47 = (object)(&obj48);
				object obj49 = obj47;
				if (obj47 != null)
				{
					object obj50 = obj49;
					// not recovered: Unmanaged memory load: [3CD4D08]
					object obj51 = 0;
					// not recovered: Unmanaged memory load: [v855 @ X8_v50+126]
					object obj52 = 0;
					// not recovered: Unmanaged memory load: [v855 @ X8_v50+126]
					if ((nint)0 == 0)
					{
						goto IL_063b;
					}
					// not recovered: Unmanaged memory load: [v855 @ X8_v50+90]
					object obj53 = (nint)0 + (nint)8;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v945 @ X10_v21-8]
						if (0 == (nint)obj51)
						{
							break;
						}
						obj52--;
						obj53 += 16;
						if ((nint)obj52 != 1)
						{
							continue;
						}
						goto IL_063b;
					}
					object obj54 = obj50 + obj53;
					object obj55 = obj54 + 304;
					goto IL_0b44;
				}
			}
			goto IL_0819;
			IL_080b:
			NullReferenceException ex9 = new NullReferenceException();
			goto IL_0819;
			IL_07ef:
			NullReferenceException ex10 = new NullReferenceException();
			goto IL_07fd;
			IL_0819:
			OutOfMemoryException ex11 = new OutOfMemoryException();
			// not recovered: Method not found @186C100
			goto IL_0836;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6000037")]
		[Address(RVA = "0x1BEFD78", Offset = "0x1BEBD78", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x200000E")]
	private struct _003COnLoggedIn_003Ed__8 : IAsyncStateMachine
	{
		[Token(Token = "0x4000021")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000022")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4000023")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public StatsService _003C_003E4__this;

		[Token(Token = "0x4000024")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x6000038")]
		[Address(RVA = "0x1BEFDE0", Offset = "0x1BEBDE0", Length = "0x1C4")]
		private unsafe void MoveNext()
		{
			TaskAwaiter awaiter2 = default;
			if (_003C_003E1__state != 0)
			{
				nint num = default;
				if (_003C_003E4__this != null)
				{
					if (!((EOSService)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)).TryGetProductUserId(out ProductUserId productUserId))
					{
						goto IL_0143;
					}
					Task task = _003C_003E4__this.RefreshPlayerStatsAsync(productUserId);
					bool flag = task == null;
					num = (nint)productUserId;
					if (!flag)
					{
						TaskAwaiter awaiter = task.GetAwaiter();
						bool isCompleted = awaiter2.IsCompleted;
						bool flag2 = !isCompleted;
						object obj = !flag2;
						if (obj == null)
						{
							_003C_003E1__state = 0;
							object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
							obj2 = awaiter2;
							// not recovered: Method not found @1833880
							AsyncVoidMethodBuilder asyncVoidMethodBuilder = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_02ee;
					}
				}
				else
				{
					NullReferenceException ex = new NullReferenceException();
				}
				NullReferenceException ex2 = new NullReferenceException();
				bool flag3 = num != 1;
				NullReferenceException ex3 = ex2;
				if (!flag3)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Unmanaged memory load: [3CD4FE8]
					object obj3 = 0;
					object obj5 = default;
					object obj4 = obj5;
					// not recovered: Method not found @1834088
					object obj7 = default;
					object obj6 = obj7 & 1;
					if (obj6 != null)
					{
						object obj8 = 0;
						object obj10 = default;
						object obj9 = (object)(&obj10);
						object obj11 = 0;
						// not recovered: Method not found @3AE3D80
						_003C_003E1__state = -2;
						AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						// not recovered: Unmanaged memory load: [v142 @ X20_v11+v118 @ X21_v3*8]
						((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->SetException((Exception)0);
						return;
					}
					// not recovered: Method not found @3AE3E10
					object obj12 = obj5;
					num = 61776440;
					// not recovered: Method not found @3AE3E20
					// not recovered: Method not found @3AE3D80
					NullReferenceException ex4 = default;
					ex3 = ex4;
				}
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			_003C_003Eu__1 = (TaskAwaiter)0;
			_003C_003E1__state = -1;
			awaiter2 = _003C_003Eu__1;
			goto IL_02ee;
			IL_0143:
			_003C_003E1__state = -2;
			AsyncVoidMethodBuilder asyncVoidMethodBuilder3 = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder3)->SetResult();
			return;
			IL_02ee:
			awaiter2.GetResult();
			goto IL_0143;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6000039")]
		[Address(RVA = "0x1BEFFA4", Offset = "0x1BEBFA4", Length = "0xC")]
		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			AsyncVoidMethodBuilder asyncVoidMethodBuilder = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder)->SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x200000F")]
	private struct _003CRefreshPlayerStatsAsync_003Ed__11 : IAsyncStateMachine
	{
		[Token(Token = "0x4000025")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000026")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4000027")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public ProductUserId productUserId;

		[Token(Token = "0x4000028")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private _003C_003Ec__DisplayClass11_0 _003C_003E8__1;

		[Token(Token = "0x4000029")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		public StatsService _003C_003E4__this;

		[Token(Token = "0x400002A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter<List<Stat>> _003C_003Eu__1;

		[Token(Token = "0x400002B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
		private TaskAwaiter _003C_003Eu__2;

		[Token(Token = "0x600003A")]
		[Address(RVA = "0x1BEFFB0", Offset = "0x1BEBFB0", Length = "0x470")]
		private unsafe void MoveNext()
		{
			StatsService statsService = _003C_003E4__this;
			TaskAwaiter awaiter = default;
			TaskAwaiter<System.__Canon> taskAwaiter;
			object obj4;
			if (_003C_003E1__state != 0)
			{
				if (_003C_003E1__state == 1)
				{
					_003C_003Eu__2 = (TaskAwaiter)0;
					_003C_003E1__state = -1;
					awaiter = _003C_003Eu__2;
					goto IL_0367;
				}
				// not recovered: Unmanaged memory load: [3CE2080]
				object obj = 0;
				object obj2 = new object();
				object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
				obj3 = obj2;
				// not recovered: Method not found @1833880
				Task<List<Stat>> task = QueryPlayerStatsAsync(productUserId);
				bool flag = task == null;
				obj4 = obj2;
				if (flag)
				{
					goto IL_04bd;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj6 = default;
				object obj5 = obj6 & 1;
				bool flag2 = obj5 == null;
				TaskAwaiter<System.__Canon> awaiter2 = default;
				taskAwaiter = awaiter2;
				if (flag2)
				{
					_003C_003E1__state = 0;
					object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
					obj7 = awaiter2;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
					return;
				}
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter<List<Stat>>)0;
				_003C_003E1__state = -1;
				taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			}
			System.__Canon result = taskAwaiter.GetResult();
			System.__Canon _Canon2;
			if (_003C_003E8__1 != null)
			{
				object obj8 = _003C_003E8__1 + 16;
				obj8 = result;
				// not recovered: Method not found @1833880
				if (_003C_003E4__this != null)
				{
					object obj9 = _003C_003E8__1;
					if (_003C_003E8__1 == null)
					{
						goto IL_0475;
					}
					// not recovered: Unmanaged memory load: [3CE2070]
					object obj10 = 0;
					object obj11 = default;
					Func<System.__Canon, System.__Canon, System.__Canon> func = new Func<System.__Canon, System.__Canon, System.__Canon>(_003C_003E8__1, (IntPtr)obj11);
					// not recovered: Unmanaged memory load: [3CE2078]
					obj11 = 0;
					bool flag3 = statsService._playerStats == null;
					Func<System.__Canon, System.__Canon, System.__Canon> func2 = null;
					System.__Canon _Canon = (System.__Canon)obj11;
					_Canon2 = (System.__Canon)(object)_003C_003E8__1;
					if (flag3)
					{
						goto IL_048b;
					}
					// not recovered: Unmanaged memory load: [3CE2068]
					object obj12 = 0;
					ConcurrentDictionary<ProductUserId, List<Stat>> playerStats = statsService._playerStats;
					ProductUserId key = productUserId;
					// not recovered: Unmanaged memory load: [v130 @ X24_v9 (System.Object)+10]
					System.__Canon _Canon3 = ((ConcurrentDictionary<System.__Canon, System.__Canon>)(object)playerStats).AddOrUpdate((System.__Canon)(object)key, (System.__Canon)0, func);
					AchievementsService instance = AchievementsService.Instance;
					bool flag4 = instance == null;
					func2 = func;
					// not recovered: Unmanaged memory load: [v130 @ X24_v9 (System.Object)+10]
					_Canon = (System.__Canon)0;
					_Canon2 = (System.__Canon)(object)productUserId;
					if (flag4)
					{
						goto IL_0499;
					}
					Task task2 = instance.RefreshAsync();
					bool flag5 = task2 == null;
					func2 = func;
					// not recovered: Unmanaged memory load: [v130 @ X24_v9 (System.Object)+10]
					_Canon = (System.__Canon)0;
					obj4 = productUserId;
					if (!flag5)
					{
						TaskAwaiter awaiter3 = task2.GetAwaiter();
						bool isCompleted = awaiter.IsCompleted;
						bool flag6 = !isCompleted;
						func2 = func;
						// not recovered: Unmanaged memory load: [v130 @ X24_v9 (System.Object)+10]
						_Canon = (System.__Canon)0;
						if (!flag6)
						{
							goto IL_0367;
						}
						_003C_003E1__state = 1;
						object obj13 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64));
						obj13 = awaiter;
						// not recovered: Method not found @1833880
						AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_04af;
				}
			}
			else
			{
				NullReferenceException ex = new NullReferenceException();
			}
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_0475;
			IL_04af:
			NullReferenceException ex3 = new NullReferenceException();
			goto IL_04bd;
			IL_0499:
			NullReferenceException ex4 = new NullReferenceException();
			obj4 = _Canon2;
			goto IL_04af;
			IL_0475:
			NullReferenceException ex5 = new NullReferenceException();
			_Canon2 = result;
			goto IL_048b;
			IL_04bd:
			NullReferenceException ex6 = new NullReferenceException();
			bool flag7 = (nint)obj4 != 1;
			NullReferenceException ex7 = ex6;
			if (!flag7)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj14 = 0;
				object obj16 = default;
				object obj15 = obj16;
				// not recovered: Method not found @1834088
				object obj18 = default;
				object obj17 = obj18 & 1;
				if (obj17 != null)
				{
					object obj19 = 0;
					object obj21 = default;
					object obj20 = (object)(&obj21);
					object obj22 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					object obj23 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
					obj23 = 0;
					// not recovered: Method not found @1833880
					// not recovered: Method not found @18338E0
					AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Unmanaged memory load: [v448 @ X20_v7+v252 @ X22_v2*8]
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj24 = obj16;
				obj4 = 61775872 + 568;
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				System.__Canon _Canon = null;
				NullReferenceException ex8 = default;
				ex7 = ex8;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_048b:
			NullReferenceException ex9 = new NullReferenceException();
			goto IL_0499;
			IL_0367:
			awaiter.GetResult();
			object obj25 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj25 = 0;
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder asyncTaskMethodBuilder4 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @1833880
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder4)->SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600003B")]
		[Address(RVA = "0x1BF0420", Offset = "0x1BEC420", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[Token(Token = "0x4000016")]
	private static readonly Lazy<StatsService> s_LazyInstance;

	[Token(Token = "0x4000017")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
	private readonly ConcurrentDictionary<ProductUserId, List<Stat>> _playerStats;

	[Token(Token = "0x17000002")]
	public static StatsService Instance
	{
		[Token(Token = "0x6000020")]
		[Address(RVA = "0x1BEE730", Offset = "0x1BEA730", Length = "0x78")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE1F60]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			if (obj3 != null)
			{
				// not recovered: Unmanaged memory load: [3CE1F68]
				object obj4 = 0;
				// not recovered: Method not found @2A00CDC
				StatsService result = default;
				return result;
			}
			return (StatsService)(object)new NullReferenceException();
		}
	}

	[Token(Token = "0x6000021")]
	[Address(RVA = "0x1BEE7A8", Offset = "0x1BEA7A8", Length = "0x88")]
	private StatsService()
	{
		// not recovered: Unmanaged memory load: [3CE1F70]
		object obj = 0;
		ConcurrentDictionary<System.__Canon, System.__Canon> concurrentDictionary = new ConcurrentDictionary<System.__Canon, System.__Canon>();
		object obj2 = this + 32;
		obj2 = concurrentDictionary;
		// not recovered: Method not found @1833880
		base._002Ector();
	}

	[Token(Token = "0x6000022")]
	[Address(RVA = "0x1BEE830", Offset = "0x1BEA830", Length = "0xC8")]
	unsafe ~StatsService()
	{
		object obj;
		OutOfMemoryException ex;
		if (this != null)
		{
			nint num = (nint)this;
			// not recovered: Indirect call: [v12 @ X8_v10 (Il2CppClass<PlayEveryWare.EpicOnlineServices.StatsService>)+180] (should have been resolved before IL gen)
			obj = 0;
			ex = null;
			goto IL_0170;
		}
		NullReferenceException ex2 = new NullReferenceException();
		obj = 0;
		ex = null;
		goto IL_00ba;
		IL_00c8:
		OutOfMemoryException ex3 = new OutOfMemoryException();
		goto IL_00d6;
		IL_00d6:
		// not recovered: Method not found @186C100
		if (0 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj = 1;
		}
		else
		{
			if (0 != 1)
			{
				// not recovered: Method not found @1603308
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj2 = default;
			ex = (OutOfMemoryException)obj2;
		}
		goto IL_0170;
		IL_0170:
		object obj4 = default;
		object obj3 = (object)(&obj4);
		if (obj3 == null)
		{
			goto IL_00ba;
		}
		((EOSService)obj3).Finalize();
		bool flag = ex == null;
		object obj5 = !flag;
		if (obj5 != null)
		{
			goto IL_00c8;
		}
		bool flag2 = obj == null;
		object obj6 = !flag2;
		ex3 = ex;
		if (obj6 == null)
		{
			return;
		}
		goto IL_00d6;
		IL_00ba:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_00c8;
	}

	[Token(Token = "0x6000023")]
	[Address(RVA = "0x1BEE8F8", Offset = "0x1BEA8F8", Length = "0x60")]
	protected override void Reset()
	{
		((ConcurrentDictionary<System.__Canon, System.__Canon>)(object)_playerStats).Clear();
		object obj = this + 16;
		obj = 0;
		// not recovered: Method not found @1833880
	}

	[Conditional("ENABLE_DEBUG_STATS_SERVICE")]
	[Token(Token = "0x6000024")]
	[Address(RVA = "0x1BEE958", Offset = "0x1BEA958", Length = "0x58")]
	private static void Log(string toPrint)
	{
		Debug.Log(toPrint);
	}

	[AsyncStateMachine(typeof(_003COnLoggedIn_003Ed__8))]
	[Token(Token = "0x6000025")]
	[Address(RVA = "0x1BEE9B0", Offset = "0x1BEA9B0", Length = "0x80")]
	protected unsafe override void OnLoggedIn(AuthenticationListener.LoginChangeKind changeType)
	{
		AsyncVoidMethodBuilder asyncVoidMethodBuilder = AsyncVoidMethodBuilder.Create();
		_003COnLoggedIn_003Ed__8 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 40));
		// not recovered: Method not found @1833880
		AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->Start(ref stateMachine);
	}

	[Token(Token = "0x6000026")]
	[Address(RVA = "0x1BEEA30", Offset = "0x1BEAA30", Length = "0xA8")]
	private static StatsInterface GetEOSStatsInterface()
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		if (instance != null)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v69 @ X0_v10+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v53 @ X8_v8+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v53 @ X8_v8+38]
				return ((PlatformInterface)0).GetStatsInterface();
			}
		}
		return (StatsInterface)(object)new NullReferenceException();
	}

	[AsyncStateMachine(typeof(_003CInternalRefreshAsync_003Ed__10))]
	[Token(Token = "0x6000027")]
	[Address(RVA = "0x1BEEAD8", Offset = "0x1BEAAD8", Length = "0xC4")]
	protected unsafe override Task InternalRefreshAsync()
	{
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = AsyncTaskMethodBuilder.Create();
		_003CInternalRefreshAsync_003Ed__10 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->Start(ref stateMachine);
		AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		return ((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshPlayerStatsAsync_003Ed__11))]
	[Token(Token = "0x6000028")]
	[Address(RVA = "0x1BEEB9C", Offset = "0x1BEAB9C", Length = "0xE4")]
	private unsafe Task RefreshPlayerStatsAsync(ProductUserId productUserId)
	{
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = AsyncTaskMethodBuilder.Create();
		_003CRefreshPlayerStatsAsync_003Ed__11 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 48));
		// not recovered: Method not found @1833880
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->Start(ref stateMachine);
		AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		return ((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->Task;
	}

	[Token(Token = "0x6000029")]
	[Address(RVA = "0x1BEEC80", Offset = "0x1BEAC80", Length = "0x2BC")]
	public unsafe Task IngestStatAsync(string statName, int ingestAmount)
	{
		// not recovered: Unmanaged memory load: [3CE1F88]
		object obj = 0;
		object obj2 = new object();
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		if (instance != null)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj3 = 0;
			object obj4 = obj3;
			// not recovered: Unmanaged memory load: [3CD9578]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v199 @ X0_v14+98]
			object obj6 = 0;
			// not recovered: Method not found @1833880
			IngestStatOptions ingestStatOptions = default;
			object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref ingestStatOptions, 16));
			// not recovered: Method not found @1833880
			// not recovered: Unknown call target operand: "SzArrayNew"
			Utf8String utf8String = statName;
			// not recovered: Method not found @1833880
			object obj8 = default;
			if (obj8 != null)
			{
				// not recovered: Unmanaged memory load: [v246 @ X0_v20+18]
				if ((nint)0 == 0)
				{
					goto IL_01f2;
				}
				// not recovered: Unmanaged memory load: [3CE1F98]
				object obj9 = 0;
				object obj10 = obj8 + 32;
				object obj11 = default;
				obj10 = obj11;
				// not recovered: Method not found @1833880
				object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref ingestStatOptions, 8));
				// not recovered: Method not found @1833880
				TaskCompletionSource<System.__Canon> taskCompletionSource = new TaskCompletionSource<System.__Canon>();
				if (obj2 != null)
				{
					// not recovered: Unmanaged memory load: [3CD9580]
					object obj13 = 0;
					// not recovered: Unmanaged memory load: [3CE1FA0]
					object obj14 = 0;
					object obj15 = obj2 + 16;
					obj15 = taskCompletionSource;
					// not recovered: Method not found @1833880
					StatsInterface eOSStatsInterface = GetEOSStatsInterface();
					OnIngestStatCompleteCallback completionDelegate = new OnIngestStatCompleteCallback(obj2, (IntPtr)obj14);
					if ((object)eOSStatsInterface != null)
					{
						IngestStatOptions options = default;
						eOSStatsInterface.IngestStat(ref options, null, completionDelegate);
						object obj16 = obj15;
						if (obj15 != null)
						{
							// not recovered: Unmanaged memory load: [v146 @ X8_v16+10]
							return (Task)0;
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_01f2;
		IL_01f2:
		return (Task)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x600002A")]
	[Address(RVA = "0x1BEEF44", Offset = "0x1BEAF44", Length = "0x254")]
	private unsafe static Task<List<Stat>> QueryPlayerStatsAsync(ProductUserId productUserId)
	{
		// not recovered: Unmanaged memory load: [3CE1FA8]
		object obj = 0;
		object obj2 = new object();
		if (obj2 != null)
		{
			object obj3 = obj2 + 24;
			obj3 = productUserId;
			// not recovered: Method not found @1833880
			if (obj3 != null)
			{
				if (!((ProductUserId)obj3).IsValid())
				{
					// not recovered: Unmanaged memory load: [3CE1FB8]
					object obj4 = 0;
					List<Stat> result = new List<Stat>();
					return (Task<List<Stat>>)(object)Task.FromResult((System.__Canon)(object)result);
				}
				StatsInterface eOSStatsInterface = GetEOSStatsInterface();
				// not recovered: Method not found @1833880
				object obj6 = default;
				object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj6, 64));
				// not recovered: Method not found @1833880
				// not recovered: Method not found @3AE3D60
				// not recovered: Unmanaged memory load: [3CE1FD0]
				object obj7 = 0;
				TaskCompletionSource<System.__Canon> taskCompletionSource = new TaskCompletionSource<System.__Canon>();
				object obj8 = obj2 + 16;
				obj8 = taskCompletionSource;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE1FC0]
				object obj9 = 0;
				object obj10 = default;
				OnQueryStatsCompleteCallback completionDelegate = new OnQueryStatsCompleteCallback(obj2, (IntPtr)obj10);
				// not recovered: Unmanaged memory load: [3CE1FE0]
				obj10 = 0;
				if ((object)eOSStatsInterface != null)
				{
					QueryStatsOptions options = default;
					eOSStatsInterface.QueryStats(ref options, null, completionDelegate);
					object obj11 = obj8;
					if (obj8 != null)
					{
						// not recovered: Unmanaged memory load: [v103 @ X8_v24+10]
						return (Task<List<Stat>>)0;
					}
				}
			}
		}
		return (Task<List<Stat>>)(object)new NullReferenceException();
	}

	[Token(Token = "0x600002B")]
	[Address(RVA = "0x1BEF1A0", Offset = "0x1BEB1A0", Length = "0x20C")]
	private unsafe static List<Stat> GetCachedPlayerStats(ProductUserId productUserId)
	{
		StatsInterface eOSStatsInterface = GetEOSStatsInterface();
		// not recovered: Method not found @1833880
		List<Stat> list;
		if ((object)eOSStatsInterface != null)
		{
			// not recovered: Unmanaged memory load: [3CE1FB8]
			object obj = 0;
			GetStatCountOptions options = default;
			uint statsCount = eOSStatsInterface.GetStatsCount(ref options);
			Stat? stat = (Stat?)obj;
			list = new List<Stat>();
			// not recovered: Method not found @1833880
			if (statsCount == 0)
			{
				goto IL_028b;
			}
			// not recovered: Unmanaged memory load: [3CE1FE8]
			object obj2 = 0;
			object obj3 = 0;
			CopyStatByIndexOptions options2 = default;
			Stat? stat2 = default;
			ProductUserId productUserId2 = default;
			while (true)
			{
				Result result = eOSStatsInterface.CopyStatByIndex(ref options2, out var outStat);
				bool flag = result == Result.Success;
				object obj4 = !flag;
				if (obj4 == null)
				{
					bool flag2 = (Stat)outStat == (Stat)(object)0;
					stat = outStat;
					if (!flag2)
					{
						Stat value = stat2.Value;
						if (list == null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v202 @ X0_v14 (System.Collections.Generic.List`1<Epic.OnlineServices.Stats.Stat>)+10]
						object obj5 = 0;
						// not recovered: Unmanaged memory load: [v202 @ X0_v14 (System.Collections.Generic.List`1<Epic.OnlineServices.Stats.Stat>)+1C]
						object obj6 = (nint)0 + (nint)1;
						object obj7 = obj2;
						// not recovered: Unmanaged memory load: [v202 @ X0_v14 (System.Collections.Generic.List`1<Epic.OnlineServices.Stats.Stat>)+10]
						if ((nint)0 == 0)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v202 @ X0_v14 (System.Collections.Generic.List`1<Epic.OnlineServices.Stats.Stat>)+18]
						nint num = 0;
						// not recovered: Unmanaged memory load: [v368 @ X9_v5+18]
						bool flag3 = num < 0;
						object obj8 = !flag3;
						if (obj8 == null)
						{
							// not recovered: Unmanaged memory load: [v202 @ X0_v14 (System.Collections.Generic.List`1<Epic.OnlineServices.Stats.Stat>)+18]
							object obj9 = (nint)0 + (nint)1;
							// not recovered: Unmanaged memory load: [v202 @ X0_v14 (System.Collections.Generic.List`1<Epic.OnlineServices.Stats.Stat>)+18]
							nint num2 = 0;
							// not recovered: Unmanaged memory load: [v368 @ X9_v5+18]
							bool flag4 = num2 < 0;
							object obj10 = !flag4;
							if (obj10 != null)
							{
								goto IL_029e;
							}
							// not recovered: Unmanaged memory load: [v202 @ X0_v14 (System.Collections.Generic.List`1<Epic.OnlineServices.Stats.Stat>)+10]
							nint num3 = 0;
							// not recovered: Unmanaged memory load: [v202 @ X0_v14 (System.Collections.Generic.List`1<Epic.OnlineServices.Stats.Stat>)+18]
							stat = (Stat?)(object)(num3 + 0);
							object obj11 = (Nullable)stat + 32;
							// not recovered: Method not found @1833880
						}
						else
						{
							// not recovered: Unmanaged memory load: [v194 @ X8_v14+38]
							stat = (Stat?)(object)0;
							list.AddWithResize((Stat)(&productUserId2));
						}
					}
				}
				obj3++;
				if ((int)statsCount != (nint)obj3)
				{
					continue;
				}
				goto IL_028b;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_029e;
		IL_028b:
		return list;
		IL_029e:
		return (List<Stat>)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x600002C")]
	[Address(RVA = "0x1BEF3AC", Offset = "0x1BEB3AC", Length = "0x118")]
	static StatsService()
	{
		// not recovered: Unmanaged memory load: [3CE1FF0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE1FF8]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE2010]
		object obj3 = 0;
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [3CE2008]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CE2000]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [3CE1F60]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v62 @ X0_v3+98]
		object obj8 = 0;
		Func<System.__Canon> func = new Func<System.__Canon>(obj8, (IntPtr)obj3);
		object obj9 = null;
		// not recovered: Method not found @2A004BC
		object obj10 = obj7;
		// not recovered: Unmanaged memory load: [v88 @ X8_v5+98]
		object obj11 = 0;
		obj11 = obj9;
		object obj12 = obj7;
		// not recovered: Method not found @1833880
	}
}
