using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Epic.OnlineServices;
using Epic.OnlineServices.Achievements;
using Unity.IL2CPP.Metadata;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000002")]
public abstract class EOSService : IDisposable
{
	[Token(Token = "0x2000003")]
	public delegate void ServiceUpdatedEventHandler();

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000005")]
	private struct _003CExecuteWithAuthRetryAsync_003Ed__21<T> : IAsyncStateMachine
	{
		[Token(Token = "0x4000005")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000006")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public AsyncTaskMethodBuilder<(Result ResultCode, T Value)> _003C_003Et__builder;

		[Token(Token = "0x4000007")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public EOSService _003C_003E4__this;

		[Token(Token = "0x4000008")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public Func<ProductUserId, Task<(Result ResultCode, T Value)>> operation;

		[Token(Token = "0x4000009")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private Result _003CresultCode_003E5__2;

		[Token(Token = "0x400000A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private T _003Cvalue_003E5__3;

		[Token(Token = "0x400000B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x400000C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private TaskAwaiter<(Result ResultCode, T Value)> _003C_003Eu__2;

		[Token(Token = "0x600001A")]
		[Address(RVA = "0x2116738", Offset = "0x2112738", Length = "0x99C")]
		private unsafe void MoveNext()
		{
			TaskAwaiter awaiter = default;
			object obj;
			int num;
			TaskAwaiter<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)> taskAwaiter;
			if (_003C_003E1__state <= 1)
			{
				if (_003C_003E1__state == 0)
				{
					_ = 0;
					_003C_003E1__state = -1;
					// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.EOSService+<ExecuteWithAuthRetryAsync>d__21`1<T>)+88]
					awaiter = (TaskAwaiter)0;
					obj = 1;
					goto IL_1097;
				}
				if (_003C_003E1__state == 1)
				{
					_ = 0;
					_003C_003E1__state = -1;
					// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.EOSService+<ExecuteWithAuthRetryAsync>d__21`1<T>)+90]
					taskAwaiter = (TaskAwaiter<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)>)0;
					num = 0;
					goto IL_03c3;
				}
			}
			else
			{
				if (_003C_003E1__state == 2)
				{
					_ = 0;
					_003C_003E1__state = -1;
					// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.EOSService+<ExecuteWithAuthRetryAsync>d__21`1<T>)+88]
					awaiter = (TaskAwaiter)0;
					num = 0;
					goto IL_10da;
				}
				if (_003C_003E1__state == 3)
				{
					_ = 0;
					_003C_003E1__state = -1;
					// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.EOSService+<ExecuteWithAuthRetryAsync>d__21`1<T>)+90]
					taskAwaiter = (TaskAwaiter<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)>)0;
					goto IL_1128;
				}
			}
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			bool flag = instance == null;
			NullReferenceException ex = (NullReferenceException)(object)instance;
			if (flag)
			{
				goto IL_0b78;
			}
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v778 @ X0_v180+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v163 @ X8_v94+10]
			Handle handle = (Handle)0;
			// not recovered: Unmanaged memory load: [v163 @ X8_v94+10]
			bool flag2 = (Handle)0 == null;
			bool flag3 = !flag2;
			object obj5 = !flag3;
			Handle handle2 = null;
			ref _003CExecuteWithAuthRetryAsync_003Ed__21<PlayerAchievement> reference;
			nint num2 = default;
			if (obj5 == null)
			{
				// not recovered: Unmanaged memory load: [v163 @ X8_v94+10]
				bool flag4 = (nint)0 == 0;
				reference = ref *(_003CExecuteWithAuthRetryAsync_003Ed__21<PlayerAchievement>*)null;
				num2 = unchecked((nint)null);
				ex = (NullReferenceException)flag2;
				if (flag4)
				{
					goto IL_0d1c;
				}
				// not recovered: Unmanaged memory load: [v163 @ X8_v94+10]
				flag2 = ((ProductUserId)0).IsValid();
				bool flag5 = !flag2;
				object obj6 = !flag5;
				handle2 = null;
				reference = ref *(_003CExecuteWithAuthRetryAsync_003Ed__21<PlayerAchievement>*)null;
				num2 = unchecked((nint)null);
				ex = (NullReferenceException)flag2;
				if (obj6 != null)
				{
					goto IL_1062;
				}
			}
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.EOSService+<ExecuteWithAuthRetryAsync>d__21`1<T>)+20]
			bool flag6 = (nint)0 == 0;
			reference = ref *(_003CExecuteWithAuthRetryAsync_003Ed__21<PlayerAchievement>*)null;
			num2 = (nint)handle2;
			ex = (NullReferenceException)flag2;
			if (flag6)
			{
				goto IL_0c4a;
			}
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.EOSService+<ExecuteWithAuthRetryAsync>d__21`1<T>)+20]
			Task task = ((EOSService)0).WhenAuthenticatedAsync();
			bool flag7 = task == null;
			reference = ref *(_003CExecuteWithAuthRetryAsync_003Ed__21<PlayerAchievement>*)null;
			num2 = 30000;
			ex = (NullReferenceException)(object)task;
			if (flag7)
			{
				goto IL_0c90;
			}
			TaskAwaiter awaiter2 = task.GetAwaiter();
			if (awaiter.IsCompleted)
			{
				reference = ref *(_003CExecuteWithAuthRetryAsync_003Ed__21<PlayerAchievement>*)null;
				obj = 0;
				goto IL_1097;
			}
			_003C_003E1__state = 0;
			object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 136));
			obj7 = awaiter;
			// not recovered: Method not found @1833880
			nint num3 = 0;
			// not recovered: Unmanaged memory load: [v1226 @ X8_v97 (Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.EOSService+<ExecuteWithAuthRetryAsync>d__21`1::MoveNext>)+28]
			object obj8 = 0;
			AsyncTaskMethodBuilder<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref System.Runtime.CompilerServices.Unsafe.As<_003CExecuteWithAuthRetryAsync_003Ed__21<T>, _003CExecuteWithAuthRetryAsync_003Ed__21<PlayerAchievement>>(ref this));
			object obj9 = 0;
			reference = ref System.Runtime.CompilerServices.Unsafe.As<_003CExecuteWithAuthRetryAsync_003Ed__21<T>, _003CExecuteWithAuthRetryAsync_003Ed__21<PlayerAchievement>>(ref this);
			num2 = (nint)(&awaiter);
			ex = (NullReferenceException)asyncTaskMethodBuilder;
			goto IL_0a30;
			IL_100c:
			// not recovered: Method not found @3AE3E30
			// not recovered: Method not found @15D4904
			return;
			IL_0c04:
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			nint num4 = 0;
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			bool flag8 = num4 != 0;
			obj9 = 0;
			if (!flag8)
			{
				ex = new NullReferenceException();
				goto IL_0c4a;
			}
			goto IL_100c;
			IL_0cd6:
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			nint num5 = 0;
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			bool flag9 = num5 != 0;
			obj9 = 0;
			if (!flag9)
			{
				ex = new NullReferenceException();
				goto IL_0d1c;
			}
			goto IL_100c;
			IL_0c4a:
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			nint num6 = 0;
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			bool flag10 = num6 != 0;
			obj9 = 0;
			if (!flag10)
			{
				ex = new NullReferenceException();
				goto IL_0c90;
			}
			goto IL_100c;
			IL_0bbe:
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			nint num7 = 0;
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			bool flag11 = num7 != 0;
			obj9 = 0;
			if (!flag11)
			{
				ex = new NullReferenceException();
				goto IL_0c04;
			}
			goto IL_100c;
			IL_0b78:
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			nint num8 = 0;
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			bool flag12 = num8 != 0;
			obj9 = 0;
			if (!flag12)
			{
				ex = new NullReferenceException();
				goto IL_0bbe;
			}
			goto IL_100c;
			IL_0da8:
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			nint num9 = 0;
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			bool flag13 = num9 != 0;
			obj9 = 0;
			if (!flag13)
			{
				ex = new NullReferenceException();
				bool flag14 = num2 != 1;
				NullReferenceException ex2 = ex;
				if (!flag14)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Unmanaged memory load: [3CD4FE8]
					object obj10 = 0;
					object obj12 = default;
					object obj11 = obj12;
					num2 = (nint)obj11;
					// not recovered: Method not found @1834088
					object obj14 = default;
					object obj13 = obj14 & 1;
					if (obj13 != null)
					{
						object obj15 = 0;
						object obj17 = default;
						object obj16 = (object)(&obj17);
						object obj18 = 0;
						// not recovered: Method not found @3AE3D80
						_003C_003E1__state = -2;
						_ = 0;
						_ = 0;
						_ = 0;
						_ = 0;
						_ = 0;
						object obj19 = 0;
						if ((nint)obj19 == 1)
						{
							ArgumentNullException ex3 = new ArgumentNullException();
						}
						nint num10 = 0;
						AsyncTaskMethodBuilder<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						// not recovered: Unmanaged memory load: [v1229 @ X8_v53 (Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.EOSService+<ExecuteWithAuthRetryAsync>d__21`1::MoveNext>)+A8]
						reference = ref *(_003CExecuteWithAuthRetryAsync_003Ed__21<PlayerAchievement>*)null;
						// not recovered: Unmanaged memory load: [v1306 @ X21_v15+v1185 @ X25_v5*8]
						((AsyncTaskMethodBuilder<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)>*)asyncTaskMethodBuilder2)->SetException((Exception)0);
						obj9 = 0;
						// not recovered: Unmanaged memory load: [v1306 @ X21_v15+v1185 @ X25_v5*8]
						num2 = 0;
						ex = (NullReferenceException)asyncTaskMethodBuilder2;
						goto IL_0a30;
					}
					// not recovered: Method not found @3AE3E10
					ex = (NullReferenceException)obj12;
					// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
					nint num11 = 0;
					// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
					bool flag15 = num11 != 0;
					obj9 = 0;
					if (flag15)
					{
						goto IL_100c;
					}
					num2 = 61776440;
					// not recovered: Method not found @3AE3E20
					// not recovered: Method not found @3AE3D80
					reference = ref *(_003CExecuteWithAuthRetryAsync_003Ed__21<PlayerAchievement>*)null;
					NullReferenceException ex4 = default;
					ex2 = ex4;
				}
				// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
				nint num12 = 0;
				// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
				bool flag16 = num12 != 0;
				obj9 = 0;
				if (!flag16)
				{
					// not recovered: Method not found @1924FDC
					obj9 = 0;
				}
			}
			goto IL_100c;
			IL_1062:
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.EOSService+<ExecuteWithAuthRetryAsync>d__21`1<T>)+28]
			object obj20 = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.EOSService+<ExecuteWithAuthRetryAsync>d__21`1<T>)+28]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v237 @ X8_v32+28]
				reference = ref *(_003CExecuteWithAuthRetryAsync_003Ed__21<PlayerAchievement>*)null;
				// not recovered: Indirect call: [v237 @ X8_v32+18] (should have been resolved before IL gen)
				bool flag17 = ex == null;
				num2 = (nint)handle;
				if (!flag17)
				{
					// not recovered: Method not found @23A211C
					// not recovered: Method not found @2380FC0
					object obj22 = default;
					object obj21 = obj22 & 1;
					bool flag18 = obj21 == null;
					TaskAwaiter<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)> awaiter3 = default;
					taskAwaiter = awaiter3;
					num = 1;
					if (!flag18)
					{
						goto IL_03c3;
					}
					_003C_003E1__state = 1;
					object obj23 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 144));
					obj23 = awaiter3;
					// not recovered: Method not found @1833880
					nint num13 = 0;
					// not recovered: Unmanaged memory load: [v1173 @ X8_v38 (Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.EOSService+<ExecuteWithAuthRetryAsync>d__21`1::MoveNext>)+60]
					obj8 = 0;
					AsyncTaskMethodBuilder<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)>*)asyncTaskMethodBuilder3)->AwaitUnsafeOnCompleted(ref awaiter3, ref System.Runtime.CompilerServices.Unsafe.As<_003CExecuteWithAuthRetryAsync_003Ed__21<T>, _003CExecuteWithAuthRetryAsync_003Ed__21<PlayerAchievement>>(ref this));
					obj9 = 0;
					reference = ref System.Runtime.CompilerServices.Unsafe.As<_003CExecuteWithAuthRetryAsync_003Ed__21<T>, _003CExecuteWithAuthRetryAsync_003Ed__21<PlayerAchievement>>(ref this);
					num2 = (nint)(&awaiter3);
					ex = (NullReferenceException)asyncTaskMethodBuilder3;
					goto IL_0a30;
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
				nint num14 = 0;
				// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
				bool flag19 = num14 != 0;
				obj9 = 0;
				if (flag19)
				{
					goto IL_100c;
				}
				ex = new NullReferenceException();
			}
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			nint num15 = 0;
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			bool flag20 = num15 != 0;
			obj9 = 0;
			if (!flag20)
			{
				ex = new NullReferenceException();
				goto IL_0aec;
			}
			goto IL_100c;
			IL_03c3:
			(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement) result = taskAwaiter.GetResult();
			(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement) tuple = default;
			object obj24 = (nint)(&tuple) | (nint)4;
			// not recovered: Method not found @3AE3D60
			// not recovered: Method not found @3AE3D60
			object obj25 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
			object obj26 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tuple, 4));
			// not recovered: Method not found @3AE3D60
			object obj27 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.EOSService+<ExecuteWithAuthRetryAsync>d__21`1<T>)+30]
			bool flag21 = ShouldRetryAfterReconnect(Result.Success);
			if (!flag21)
			{
				goto IL_0826;
			}
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.EOSService+<ExecuteWithAuthRetryAsync>d__21`1<T>)+20]
			bool flag22 = (nint)0 == 0;
			reference = ref *(_003CExecuteWithAuthRetryAsync_003Ed__21<PlayerAchievement>*)80;
			num2 = unchecked((nint)null);
			ex = (NullReferenceException)flag21;
			if (flag22)
			{
				goto IL_0bbe;
			}
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.EOSService+<ExecuteWithAuthRetryAsync>d__21`1<T>)+20]
			Task task2 = ((EOSService)0).WhenAuthenticatedAsync();
			bool flag23 = task2 == null;
			reference = ref *(_003CExecuteWithAuthRetryAsync_003Ed__21<PlayerAchievement>*)null;
			num2 = 30000;
			ex = (NullReferenceException)(object)task2;
			if (flag23)
			{
				goto IL_0c04;
			}
			TaskAwaiter awaiter4 = task2.GetAwaiter();
			bool isCompleted = awaiter.IsCompleted;
			bool flag24 = !isCompleted;
			object obj28 = !flag24;
			reference = ref *(_003CExecuteWithAuthRetryAsync_003Ed__21<PlayerAchievement>*)null;
			if (obj28 == null)
			{
				_003C_003E1__state = 2;
				object obj29 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 136));
				obj29 = awaiter;
				// not recovered: Method not found @1833880
				nint num16 = 0;
				// not recovered: Unmanaged memory load: [v1227 @ X8_v87 (Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.EOSService+<ExecuteWithAuthRetryAsync>d__21`1::MoveNext>)+28]
				obj8 = 0;
				AsyncTaskMethodBuilder<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)> asyncTaskMethodBuilder4 = (AsyncTaskMethodBuilder<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncTaskMethodBuilder<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)>*)asyncTaskMethodBuilder4)->AwaitUnsafeOnCompleted(ref awaiter, ref System.Runtime.CompilerServices.Unsafe.As<_003CExecuteWithAuthRetryAsync_003Ed__21<T>, _003CExecuteWithAuthRetryAsync_003Ed__21<PlayerAchievement>>(ref this));
				obj9 = 0;
				reference = ref System.Runtime.CompilerServices.Unsafe.As<_003CExecuteWithAuthRetryAsync_003Ed__21<T>, _003CExecuteWithAuthRetryAsync_003Ed__21<PlayerAchievement>>(ref this);
				num2 = (nint)(&awaiter);
				ex = (NullReferenceException)asyncTaskMethodBuilder4;
				goto IL_0a30;
			}
			goto IL_10da;
			IL_0c90:
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			nint num17 = 0;
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			bool flag25 = num17 != 0;
			obj9 = 0;
			if (!flag25)
			{
				ex = new NullReferenceException();
				goto IL_0cd6;
			}
			goto IL_100c;
			IL_0a30:
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			nint num18 = 0;
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			if (num18 == 0)
			{
				return;
			}
			goto IL_100c;
			IL_0826:
			object obj30 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
			// not recovered: Method not found @3AE3D60
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.EOSService+<ExecuteWithAuthRetryAsync>d__21`1<T>)+30]
			object obj31 = default;
			tuple = ((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)0, (PlayerAchievement)(&obj31));
			// not recovered: Method not found @3AE3D60
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)> asyncTaskMethodBuilder5 = (AsyncTaskMethodBuilder<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			_ = 0;
			_ = 0;
			_ = 0;
			_ = 0;
			_ = 0;
			nint num19 = 0;
			// not recovered: Method not found @3AE3D60
			((AsyncTaskMethodBuilder<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)>*)asyncTaskMethodBuilder5)->SetResult(((Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement))(&tuple));
			obj9 = 0;
			obj8 = 0;
			// not recovered: Unmanaged memory load: [v1113 @ X8_v82 (Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.EOSService+<ExecuteWithAuthRetryAsync>d__21`1::MoveNext>)+B0]
			reference = ref *(_003CExecuteWithAuthRetryAsync_003Ed__21<PlayerAchievement>*)null;
			num2 = (nint)(&tuple);
			ex = (NullReferenceException)asyncTaskMethodBuilder5;
			goto IL_0a30;
			IL_10da:
			awaiter.GetResult();
			bool flag26 = num == 0;
			object obj32 = !flag26;
			if (obj32 == null)
			{
			}
			EOSManager.EOSSingleton instance2 = EOSManager.Instance;
			bool flag27 = instance2 == null;
			num2 = unchecked((nint)null);
			ex = (NullReferenceException)(object)instance2;
			if (!flag27)
			{
				// not recovered: Unmanaged memory load: [3CD8890]
				object obj33 = 0;
				object obj34 = obj33;
				// not recovered: Unmanaged memory load: [v839 @ X0_v20+98]
				object obj35 = 0;
				// not recovered: Unmanaged memory load: [v841 @ X8_v12+10]
				bool flag28 = (Handle)0 != null;
				if (flag28)
				{
					// not recovered: Unmanaged memory load: [v841 @ X8_v12+10]
					bool flag29 = (nint)0 == 0;
					reference = ref *(_003CExecuteWithAuthRetryAsync_003Ed__21<PlayerAchievement>*)null;
					num2 = unchecked((nint)null);
					ex = (NullReferenceException)flag28;
					if (flag29)
					{
						goto IL_0cd6;
					}
					// not recovered: Unmanaged memory load: [v841 @ X8_v12+10]
					bool flag30 = ((ProductUserId)0).IsValid();
					if (flag30)
					{
						// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.EOSService+<ExecuteWithAuthRetryAsync>d__21`1<T>)+28]
						object obj36 = 0;
						// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.EOSService+<ExecuteWithAuthRetryAsync>d__21`1<T>)+28]
						bool flag31 = (nint)0 == 0;
						reference = ref *(_003CExecuteWithAuthRetryAsync_003Ed__21<PlayerAchievement>*)null;
						num2 = unchecked((nint)null);
						ex = (NullReferenceException)flag30;
						if (flag31)
						{
							goto IL_0d62;
						}
						// not recovered: Unmanaged memory load: [v275 @ X8_v13+28]
						reference = ref *(_003CExecuteWithAuthRetryAsync_003Ed__21<PlayerAchievement>*)null;
						// not recovered: Indirect call: [v275 @ X8_v13+18] (should have been resolved before IL gen)
						bool flag32 = ex == null;
						// not recovered: Unmanaged memory load: [v841 @ X8_v12+10]
						num2 = 0;
						if (flag32)
						{
							goto IL_0da8;
						}
						// not recovered: Method not found @23A211C
						// not recovered: Method not found @2380FC0
						object obj38 = default;
						object obj37 = obj38 & 1;
						bool flag33 = obj37 == null;
						object obj39 = !flag33;
						TaskAwaiter<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)> awaiter5 = default;
						taskAwaiter = awaiter5;
						if (obj39 == null)
						{
							_003C_003E1__state = 3;
							object obj40 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 144));
							obj40 = awaiter5;
							// not recovered: Method not found @1833880
							nint num20 = 0;
							// not recovered: Unmanaged memory load: [v1228 @ X8_v16 (Il2CppMethodRgctx<PlayEveryWare.EpicOnlineServices.EOSService+<ExecuteWithAuthRetryAsync>d__21`1::MoveNext>)+60]
							obj8 = 0;
							AsyncTaskMethodBuilder<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)> asyncTaskMethodBuilder6 = (AsyncTaskMethodBuilder<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							((AsyncTaskMethodBuilder<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)>*)asyncTaskMethodBuilder6)->AwaitUnsafeOnCompleted(ref awaiter5, ref System.Runtime.CompilerServices.Unsafe.As<_003CExecuteWithAuthRetryAsync_003Ed__21<T>, _003CExecuteWithAuthRetryAsync_003Ed__21<PlayerAchievement>>(ref this));
							obj9 = 0;
							reference = ref System.Runtime.CompilerServices.Unsafe.As<_003CExecuteWithAuthRetryAsync_003Ed__21<T>, _003CExecuteWithAuthRetryAsync_003Ed__21<PlayerAchievement>>(ref this);
							num2 = (nint)(&awaiter5);
							ex = (NullReferenceException)asyncTaskMethodBuilder6;
							goto IL_0a30;
						}
						goto IL_1128;
					}
				}
				goto IL_0826;
			}
			goto IL_0aec;
			IL_0d62:
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			nint num21 = 0;
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			bool flag34 = num21 != 0;
			obj9 = 0;
			if (!flag34)
			{
				ex = new NullReferenceException();
				goto IL_0da8;
			}
			goto IL_100c;
			IL_1128:
			(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement) result2 = taskAwaiter.GetResult();
			object obj41 = (nint)(&tuple) | (nint)4;
			// not recovered: Method not found @3AE3D60
			// not recovered: Method not found @3AE3D60
			object obj42 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
			object obj43 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref tuple, 4));
			// not recovered: Method not found @3AE3D60
			object obj44 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
			// not recovered: Method not found @1833880
			goto IL_0826;
			IL_0aec:
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			nint num22 = 0;
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			bool flag35 = num22 != 0;
			obj9 = 0;
			if (!flag35)
			{
				ex = new NullReferenceException();
				goto IL_0b32;
			}
			goto IL_100c;
			IL_1097:
			awaiter.GetResult();
			if (obj != null)
			{
			}
			EOSManager.EOSSingleton instance3 = EOSManager.Instance;
			bool flag36 = instance3 == null;
			num2 = unchecked((nint)null);
			ex = (NullReferenceException)(object)instance3;
			if (flag36)
			{
				goto IL_0b32;
			}
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj45 = 0;
			ex = (NullReferenceException)obj45;
			// not recovered: Unmanaged memory load: [v678 @ X0_v83 (System.NullReferenceException)+98]
			object obj46 = 0;
			// not recovered: Unmanaged memory load: [v836 @ X8_v26+10]
			handle = (Handle)0;
			num2 = unchecked((nint)null);
			goto IL_1062;
			IL_0b32:
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			nint num23 = 0;
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			bool flag37 = num23 != 0;
			obj9 = 0;
			if (!flag37)
			{
				ex = new NullReferenceException();
				goto IL_0b78;
			}
			goto IL_100c;
			IL_0d1c:
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			nint num24 = 0;
			// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
			bool flag38 = num24 != 0;
			obj9 = 0;
			if (!flag38)
			{
				ex = new NullReferenceException();
				goto IL_0d62;
			}
			goto IL_100c;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x21170D4", Offset = "0x21130D4", Length = "0x4C")]
		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @22DEB70
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000006")]
	private struct _003CRefreshAsync_003Ed__17 : IAsyncStateMachine
	{
		[Token(Token = "0x400000D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400000E")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x400000F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public EOSService _003C_003E4__this;

		[Token(Token = "0x4000010")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x600001C")]
		[Address(RVA = "0x1BEDE00", Offset = "0x1BE9E00", Length = "0x274")]
		private unsafe void MoveNext()
		{
			TaskAwaiter awaiter2 = default;
			nint num2 = default;
			if (_003C_003E1__state != 0)
			{
				EOSService eOSService = _003C_003E4__this;
				if (_003C_003E4__this != null)
				{
					if (~(eOSService.RequiresAuthentication__BackingField ? 1u : 0u) == 0)
					{
						AuthenticationListener instance = AuthenticationListener.Instance;
						if (instance == null)
						{
							goto IL_01e4;
						}
						if (!instance.IsAuthenticated)
						{
							goto IL_019a;
						}
					}
					nint num = (nint)eOSService;
					// not recovered: Unmanaged memory load: [v69 @ X8_v23 (Il2CppClass<PlayEveryWare.EpicOnlineServices.EOSService>)+1B8]
					num2 = 0;
					// not recovered: Indirect call: [v69 @ X8_v23 (Il2CppClass<PlayEveryWare.EpicOnlineServices.EOSService>)+1B0] (should have been resolved before IL gen)
					Task task = default;
					if (task != null)
					{
						TaskAwaiter awaiter = task.GetAwaiter();
						bool isCompleted = awaiter2.IsCompleted;
						bool flag = !isCompleted;
						object obj = !flag;
						if (obj == null)
						{
							_003C_003E1__state = 0;
							object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
							obj2 = awaiter2;
							// not recovered: Method not found @1833880
							AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_0344;
					}
				}
				else
				{
					NullReferenceException ex = new NullReferenceException();
				}
				NullReferenceException ex2 = new NullReferenceException();
				goto IL_01e4;
			}
			_003C_003Eu__1 = (TaskAwaiter)0;
			_003C_003E1__state = -1;
			awaiter2 = _003C_003Eu__1;
			goto IL_0344;
			IL_0344:
			awaiter2.GetResult();
			goto IL_019a;
			IL_01e4:
			NullReferenceException ex3 = new NullReferenceException();
			bool flag2 = num2 != 1;
			NullReferenceException ex4 = ex3;
			if (!flag2)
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
					AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Method not found @18338E0
					// not recovered: Unmanaged memory load: [v260 @ X20_v11+v159 @ X22_v3*8]
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj12 = obj5;
				num2 = 61776440;
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				NullReferenceException ex5 = default;
				ex4 = ex5;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_019a:
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x1BEE074", Offset = "0x1BEA074", Length = "0x68")]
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
	[Token(Token = "0x2000007")]
	private struct _003CWhenAuthenticatedAsync_003Ed__22 : IAsyncStateMachine
	{
		[Token(Token = "0x4000011")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000012")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4000013")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public int timeoutMs;

		[Token(Token = "0x4000014")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private CancellationTokenSource _003Ccts_003E5__2;

		[Token(Token = "0x4000015")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<bool> _003C_003Eu__1;

		[Token(Token = "0x600001E")]
		[Address(RVA = "0x1BEE0DC", Offset = "0x1BEA0DC", Length = "0x5EC")]
		private unsafe void MoveNext()
		{
			int num = default;
			_003CWhenAuthenticatedAsync_003Ed__22 obj5 = default;
			object obj9 = default;
			int num2 = default;
			object obj10 = default;
			OutOfMemoryException ex = default;
			nint num3;
			TaskAwaiter<bool> taskAwaiter;
			object obj22;
			object obj23;
			CancellationToken cancellationToken;
			CancellationTokenSource cancellationTokenSource;
			ref _003CWhenAuthenticatedAsync_003Ed__22 reference = default;
			int num4;
			if (_003C_003E1__state != 0)
			{
				// not recovered: Unmanaged memory load: [3CE1F58]
				object obj = 0;
				object obj2 = new object();
				// not recovered: Unmanaged memory load: [3CD8F50]
				object obj3 = 0;
				TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>();
				// not recovered: Unmanaged memory load: [3CD8F58]
				object obj4 = 0;
				cancellationTokenSource = (CancellationTokenSource)obj4;
				bool flag = obj2 == null;
				taskAwaiter = (TaskAwaiter<bool>)0;
				cancellationToken = (CancellationToken)0;
				num = _003C_003E1__state;
				obj5 = (_003CWhenAuthenticatedAsync_003Ed__22)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				if (flag)
				{
					goto IL_0703;
				}
				object obj6 = obj2 + 16;
				obj6 = taskCompletionSource;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE1F40]
				object obj7 = 0;
				CancellationTokenSource cancellationTokenSource2 = new CancellationTokenSource(timeoutMs);
				object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
				obj8 = cancellationTokenSource2;
				// not recovered: Method not found @1833880
				bool flag2 = _003C_003E1__state == 0;
				obj9 = 0;
				num2 = (int)(&obj5);
				obj10 = (object)(&num);
				ex = null;
				reference = ref *(_003CWhenAuthenticatedAsync_003Ed__22*)null;
				if (!flag2)
				{
					bool flag3 = _003Ccts_003E5__2 == null;
					taskAwaiter = (TaskAwaiter<bool>)0;
					cancellationToken = (CancellationToken)0;
					obj9 = 0;
					num2 = (int)(&obj5);
					obj10 = (object)(&num);
					ex = null;
					num3 = 0;
					num4 = (int)(&obj5);
					cancellationTokenSource = cancellationTokenSource2;
					if (flag3)
					{
						goto IL_0719;
					}
					CancellationToken token = _003Ccts_003E5__2.Token;
					// not recovered: Unmanaged memory load: [3CD4898]
					object obj11 = 0;
					object obj12 = default;
					Action callback = new Action(obj2, (IntPtr)obj12);
					// not recovered: Unmanaged memory load: [3CE1F50]
					obj12 = 0;
					CancellationTokenRegistration cancellationTokenRegistration = cancellationToken.Register(callback);
					AuthenticationListener instance = AuthenticationListener.Instance;
					// not recovered: Unmanaged memory load: [3CE0F50]
					object obj13 = 0;
					object obj14 = default;
					AuthenticationListener.AuthenticationChangedEventHandler authenticationChangedEventHandler = new AuthenticationListener.AuthenticationChangedEventHandler(obj2, (IntPtr)obj14);
					// not recovered: Unmanaged memory load: [3CE1F18]
					obj14 = 0;
					num3 = (nint)obj14;
					bool flag4 = instance == null;
					taskAwaiter = (TaskAwaiter<bool>)0;
					object obj15 = 0;
					obj9 = 0;
					num2 = (int)(&obj5);
					obj10 = (object)(&num);
					ex = null;
					num4 = (int)(&obj5);
					cancellationTokenSource = (CancellationTokenSource)obj2;
					if (flag4)
					{
						goto IL_0727;
					}
					instance.AuthenticationChanged += authenticationChangedEventHandler;
					// not recovered: Unmanaged memory load: [v50 @ X0_v69 (System.Object)+10]
					object obj16 = 0;
					// not recovered: Unmanaged memory load: [v50 @ X0_v69 (System.Object)+10]
					bool flag5 = (nint)0 == 0;
					taskAwaiter = (TaskAwaiter<bool>)0;
					obj15 = 0;
					obj9 = 0;
					num2 = (int)(&obj5);
					obj10 = (object)(&num);
					ex = null;
					num3 = 0;
					num4 = (int)(&obj5);
					cancellationTokenSource = (CancellationTokenSource)(object)authenticationChangedEventHandler;
					if (flag5)
					{
						goto IL_0735;
					}
					// not recovered: Unmanaged memory load: [v129 @ X8_v73+10]
					bool flag6 = (nint)0 == 0;
					taskAwaiter = (TaskAwaiter<bool>)0;
					obj15 = 0;
					obj9 = 0;
					num2 = (int)(&obj5);
					obj10 = (object)(&num);
					ex = null;
					reference = ref *(_003CWhenAuthenticatedAsync_003Ed__22*)null;
					num4 = (int)(&obj5);
					cancellationTokenSource = (CancellationTokenSource)(object)authenticationChangedEventHandler;
					if (flag6)
					{
						goto IL_074b;
					}
					// not recovered: Method not found @23A211C
					// not recovered: Method not found @2380FC0
					object obj18 = default;
					object obj17 = obj18 & 1;
					bool flag7 = obj17 == null;
					object obj19 = !flag7;
					TaskAwaiter<bool> awaiter = default;
					taskAwaiter = awaiter;
					obj15 = 0;
					obj9 = 0;
					num2 = (int)(&obj5);
					obj10 = (object)(&num);
					ex = null;
					reference = ref *(_003CWhenAuthenticatedAsync_003Ed__22*)null;
					num4 = (int)(&obj5);
					if (obj19 != null)
					{
						goto IL_0946;
					}
					_003C_003E1__state = 0;
					object obj20 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
					obj20 = awaiter;
					// not recovered: Method not found @1833880
					reference = ref this;
					// not recovered: Unmanaged memory load: [3CE1F38]
					object obj21 = 0;
					obj15 = obj21;
					AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					obj9 = 0;
					num2 = (int)(&obj5);
					obj10 = (object)(&num);
					ex = null;
					num = 0;
					obj22 = 1;
					num4 = (int)(&obj5);
					cancellationTokenSource = (CancellationTokenSource)(&awaiter);
					obj23 = 5;
					goto IL_09ee;
				}
			}
			else
			{
				obj9 = 0;
				num2 = (int)(&obj5);
				obj10 = (object)(&num);
				ex = null;
			}
			TaskAwaiter<bool> taskAwaiter2 = _003C_003Eu__1;
			_003C_003Eu__1 = (TaskAwaiter<bool>)0;
			_003C_003E1__state = -1;
			taskAwaiter = _003C_003Eu__1;
			cancellationToken = (CancellationToken)0;
			num = -1;
			num4 = -1;
			goto IL_0946;
			IL_0735:
			NullReferenceException ex2 = new NullReferenceException();
			reference = ref *(_003CWhenAuthenticatedAsync_003Ed__22*)num3;
			goto IL_074b;
			IL_074b:
			NullReferenceException ex3 = new NullReferenceException();
			object obj31 = default;
			if ((nint)cancellationTokenSource == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj9 = 1;
			}
			else
			{
				if ((nint)cancellationTokenSource != 1)
				{
					// not recovered: Method not found @15D5694
					bool flag8 = (nint)cancellationTokenSource != 1;
					NullReferenceException ex4 = ex3;
					if (!flag8)
					{
						// not recovered: Method not found @3AE3D70
						// not recovered: Unmanaged memory load: [3CD4FE8]
						object obj24 = 0;
						object obj26 = default;
						object obj25 = obj26;
						// not recovered: Method not found @1834088
						object obj28 = default;
						object obj27 = obj28 & 1;
						if (obj27 != null)
						{
							object obj29 = 0;
							object obj30 = (object)(&obj31);
							// not recovered: Method not found @3AE3D80
							obj22 = 0;
							object obj32 = 0;
							goto IL_0adf;
						}
						// not recovered: Method not found @3AE3E10
						object obj33 = obj26;
						cancellationTokenSource = (CancellationTokenSource)(61775872 + 568);
						// not recovered: Method not found @3AE3E20
						// not recovered: Method not found @3AE3D80
						reference = ref *(_003CWhenAuthenticatedAsync_003Ed__22*)null;
						NullReferenceException ex5 = default;
						ex4 = ex5;
					}
					// not recovered: Method not found @1924FDC
					// not recovered: Method not found @15D4904
					return;
				}
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				object obj34 = default;
				ex = (OutOfMemoryException)obj34;
			}
			obj22 = 0;
			obj23 = 0;
			goto IL_09ee;
			IL_0727:
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_0735;
			IL_09ee:
			object obj35 = obj10 & 0x80000000L;
			if (obj35 != null)
			{
				int value = ((int*)num2)->m_value;
				// not recovered: Unmanaged memory load: [v293 @ X8_v22 (System.Int32)+28]
				object obj36 = 0;
				// not recovered: Unmanaged memory load: [v293 @ X8_v22 (System.Int32)+28]
				if ((nint)0 != 0)
				{
					object obj37 = obj36;
					// not recovered: Unmanaged memory load: [3CD4D08]
					taskAwaiter2 = (TaskAwaiter<bool>)0;
					// not recovered: Unmanaged memory load: [v361 @ X8_v23+126]
					num4 = 0;
					// not recovered: Unmanaged memory load: [v361 @ X8_v23+126]
					if ((nint)0 == 0)
					{
						goto IL_057b;
					}
					// not recovered: Unmanaged memory load: [v361 @ X8_v23+90]
					TaskAwaiter<bool> taskAwaiter3 = (TaskAwaiter<bool>)((nint)0 + (nint)8);
					while (true)
					{
						// not recovered: Unmanaged memory load: [v495 @ X10_v10 (System.Runtime.CompilerServices.TaskAwaiter`1<System.Boolean>)-8]
						if ((object)0 == (object)taskAwaiter2)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v361 @ X8_v23+126]
						num4 = (int)(-1);
						taskAwaiter2 = (TaskAwaiter<bool>)(taskAwaiter3 + 16);
						bool flag9 = num4 != 1;
						taskAwaiter3 = taskAwaiter2;
						if (flag9)
						{
							continue;
						}
						goto IL_057b;
					}
					num4 = (int)taskAwaiter3;
					object obj38 = obj37 + taskAwaiter3;
					object obj39 = obj38 + 304;
					taskAwaiter2 = taskAwaiter3;
					goto IL_0a69;
				}
			}
			goto IL_0a1d;
			IL_0703:
			NullReferenceException ex7 = new NullReferenceException();
			num3 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference);
			goto IL_0719;
			IL_0719:
			NullReferenceException ex8 = new NullReferenceException();
			goto IL_0727;
			IL_0adf:
			_003C_003E1__state = -2;
			object obj40 = (object)(&obj31);
			object obj41 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj41 = 0;
			// not recovered: Method not found @1833880
			// not recovered: Method not found @18338E0
			bool flag10 = obj22 == null;
			object obj42 = !flag10;
			if (obj42 == null)
			{
			}
			AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Unmanaged memory load: [v648 @ X8_v6+v642 @ X19_v2*8]
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->SetException((Exception)0);
			return;
			IL_057b:
			// not recovered: Method not found @186D9C8
			reference = ref *(_003CWhenAuthenticatedAsync_003Ed__22*)null;
			goto IL_0a69;
			IL_0a69:
			// not recovered: Unmanaged memory load: [v541 @ X0_v25+8]
			cancellationTokenSource = (CancellationTokenSource)0;
			// not recovered: Indirect call: [v541 @ X0_v25] (should have been resolved before IL gen)
			goto IL_0a1d;
			IL_0946:
			bool result = taskAwaiter.GetResult();
			obj22 = 0;
			cancellationTokenSource = null;
			obj23 = 6;
			goto IL_09ee;
			IL_0a1d:
			bool flag11 = ex == null;
			object obj43 = !flag11;
			if (obj43 == null)
			{
				bool flag12 = obj9 == null;
				object obj44 = !flag12;
				OutOfMemoryException ex9 = ex;
				if (obj44 == null)
				{
					if ((nint)obj23 != 6)
					{
						bool flag13 = obj23 == null;
						object obj45 = !flag13;
						if (obj45 == null)
						{
							object obj32 = -1;
							goto IL_0adf;
						}
						return;
					}
					_003C_003E1__state = -2;
					object obj46 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
					obj46 = 0;
					// not recovered: Method not found @1833880
					bool flag14 = obj22 == null;
					object obj47 = !flag14;
					if (obj47 == null)
					{
					}
					AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->SetResult();
					return;
				}
			}
			else
			{
				OutOfMemoryException ex9 = new OutOfMemoryException();
			}
			// not recovered: Method not found @186C100
			goto IL_0703;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600001F")]
		[Address(RVA = "0x1BEE6C8", Offset = "0x1BEA6C8", Length = "0x68")]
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

	[CompilerGenerated]
	[Token(Token = "0x4000001")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
	private ServiceUpdatedEventHandler m_Updated;

	[CompilerGenerated]
	[Token(Token = "0x4000002")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
	private readonly bool RequiresAuthentication__BackingField;

	[Token(Token = "0x4000003")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x19")]
	private bool _disposed;

	[Token(Token = "0x17000001")]
	protected bool RequiresAuthentication
	{
		[CompilerGenerated]
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x1BED4E0", Offset = "0x1BE94E0", Length = "0x8")]
		get
		{
			return RequiresAuthentication__BackingField;
		}
	}

	[Token(Token = "0x14000001")]
	public event ServiceUpdatedEventHandler Updated
	{
		[CompilerGenerated]
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x1BED380", Offset = "0x1BE9380", Length = "0xB0")]
		add
		{
			// not recovered: Unmanaged memory load: [3CE1F00]
			object obj = 0;
			object obj2 = this + 16;
			Delegate obj3 = (Delegate)obj2;
			Delegate obj6 = default;
			while (true)
			{
				Delegate obj4 = Delegate.Combine(obj3, value);
				if ((object)obj4 != null && obj4 != obj)
				{
					break;
				}
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj5 = (((object)obj6 != obj3) ? obj6 : obj3);
				// not recovered: Method not found @1835088
				bool flag = (object)obj5 != obj3;
				obj3 = obj5;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
		[CompilerGenerated]
		[Token(Token = "0x6000002")]
		[Address(RVA = "0x1BED430", Offset = "0x1BE9430", Length = "0xB0")]
		remove
		{
			// not recovered: Unmanaged memory load: [3CE1F00]
			object obj = 0;
			object obj2 = this + 16;
			Delegate obj3 = (Delegate)obj2;
			Delegate obj6 = default;
			while (true)
			{
				Delegate obj4 = Delegate.Remove(obj3, value);
				if ((object)obj4 != null && obj4 != obj)
				{
					break;
				}
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj5 = (((object)obj6 != obj3) ? obj6 : obj3);
				// not recovered: Method not found @1835088
				bool flag = (object)obj5 != obj3;
				obj3 = obj5;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
	}

	[Token(Token = "0x6000004")]
	[Address(RVA = "0x1BED4E8", Offset = "0x1BE94E8", Length = "0xE0")]
	protected EOSService(bool requiresAuthentication = true)
	{
		// not recovered: Unmanaged memory load: [3CE0F50]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE1F08]
		object obj2 = 0;
		base._002Ector();
		RequiresAuthentication__BackingField = requiresAuthentication;
		AuthenticationListener.Instance.AuthenticationChanged += new AuthenticationListener.AuthenticationChangedEventHandler(this, (IntPtr)obj2);
		Task task = RefreshAsync();
	}

	[Token(Token = "0x6000005")]
	[Address(RVA = "0x1BED68C", Offset = "0x1BE968C", Length = "0x6C")]
	public void Dispose()
	{
		nint num = (nint)this;
		// not recovered: Indirect call: [v38 @ X8_v3 (Il2CppClass<PlayEveryWare.EpicOnlineServices.EOSService>)+180] (should have been resolved before IL gen)
		GC.SuppressFinalize(this);
	}

	[Token(Token = "0x6000006")]
	[Address(RVA = "0x1BED6F8", Offset = "0x1BE96F8", Length = "0xE4")]
	protected virtual void Dispose(bool disposing)
	{
		bool flag = (byte)(~(_disposed ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj == null)
		{
			if (disposing)
			{
				nint num = (nint)this;
				// not recovered: Indirect call: [v71 @ X8_v7 (Il2CppClass<PlayEveryWare.EpicOnlineServices.EOSService>)+190] (should have been resolved before IL gen)
				AuthenticationListener instance = AuthenticationListener.Instance;
				// not recovered: Unmanaged memory load: [3CE0F50]
				object obj2 = 0;
				object obj3 = default;
				AuthenticationListener.AuthenticationChangedEventHandler value = new AuthenticationListener.AuthenticationChangedEventHandler(this, (IntPtr)obj3);
				// not recovered: Unmanaged memory load: [3CE1F08]
				obj3 = 0;
				instance.AuthenticationChanged -= value;
			}
			_disposed = true;
		}
	}

	[Token(Token = "0x6000007")]
	[Address(RVA = "0x1BED7DC", Offset = "0x1BE97DC", Length = "0xC")]
	protected virtual void Reset()
	{
		object obj = this + 16;
		obj = 0;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000008")]
	[Address(RVA = "0x1BED7E8", Offset = "0x1BE97E8", Length = "0xB8")]
	unsafe ~EOSService()
	{
		Dispose();
		object obj = 0;
		OutOfMemoryException ex = null;
		object obj3 = default;
		nint num = default;
		object obj6 = default;
		while (true)
		{
			object obj2 = (object)(&obj3);
			OutOfMemoryException ex2;
			if (obj2 != null)
			{
				obj2.Finalize();
				bool flag = ex == null;
				object obj4 = !flag;
				num = unchecked((nint)null);
				if (obj4 == null)
				{
					bool flag2 = obj == null;
					object obj5 = !flag2;
					num = unchecked((nint)null);
					ex2 = ex;
					if (obj5 == null)
					{
						break;
					}
					goto IL_00c6;
				}
			}
			else
			{
				NullReferenceException ex3 = new NullReferenceException();
			}
			ex2 = new OutOfMemoryException();
			goto IL_00c6;
			IL_00c6:
			// not recovered: Method not found @186C100
			switch ((long)num)
			{
			case 2L:
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj = 1;
				break;
			case 1L:
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				ex = (OutOfMemoryException)obj6;
				break;
			default:
				// not recovered: Method not found @1603254
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
		}
	}

	[Token(Token = "0x6000009")]
	[Address(RVA = "0x1BED8A0", Offset = "0x1BE98A0", Length = "0x128")]
	protected unsafe bool TryGetProductUserId(out ProductUserId productUserId)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		if (instance != null)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v82 @ X0_v10+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v66 @ X8_v8+10]
			ref ProductUserId reference = ref *(ProductUserId*)null;
			// not recovered: Method not found @1833880
			if (null != productUserId)
			{
				if ((object)productUserId == null)
				{
					goto IL_00b3;
				}
				if (productUserId.IsValid())
				{
					return true;
				}
			}
			// not recovered: Unmanaged memory load: [3CE1F10]
			object message = 0;
			Debug.LogWarning(message);
			return false;
		}
		goto IL_00b3;
		IL_00b3:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x600000A")]
	[Address(RVA = "0x1BED9C8", Offset = "0x1BE99C8", Length = "0x20")]
	private void OnAuthenticationChanged(bool authenticated, AuthenticationListener.LoginChangeKind changeType)
	{
		nint num = (nint)this;
		if (authenticated)
		{
			// not recovered: Unmanaged memory load: [v0 @ X9_v1 (Il2CppClass<PlayEveryWare.EpicOnlineServices.EOSService>)+1A0]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v0 @ X9_v1 (Il2CppClass<PlayEveryWare.EpicOnlineServices.EOSService>)+1A8]
			object obj2 = 0;
			// not recovered: Indirect jump: v5 @ X3_v1 (should have been resolved before IL gen)
		}
		// not recovered: Unmanaged memory load: [v0 @ X9_v1 (Il2CppClass<PlayEveryWare.EpicOnlineServices.EOSService>)+190]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v0 @ X9_v1 (Il2CppClass<PlayEveryWare.EpicOnlineServices.EOSService>)+198]
		object obj4 = 0;
		// not recovered: Indirect jump: v22 @ X2_v1 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600000B")]
	[Address(RVA = "0x1BED9F4", Offset = "0x1BE99F4", Length = "0x4")]
	protected virtual void OnLoggedIn(AuthenticationListener.LoginChangeKind changeType)
	{
	}

	[Token(Token = "0x600000C")]
	[Address(RVA = "0x1BED9E8", Offset = "0x1BE99E8", Length = "0xC")]
	protected void OnLoggedOut(AuthenticationListener.LoginChangeKind changeType)
	{
		nint num = (nint)this;
		// not recovered: Unmanaged memory load: [v0 @ X8_v1 (Il2CppClass<PlayEveryWare.EpicOnlineServices.EOSService>)+190]
		object obj = 0;
		// not recovered: Unmanaged memory load: [v0 @ X8_v1 (Il2CppClass<PlayEveryWare.EpicOnlineServices.EOSService>)+198]
		object obj2 = 0;
		// not recovered: Indirect jump: v2 @ X2_v1 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__17))]
	[Token(Token = "0x600000D")]
	[Address(RVA = "0x1BED5C8", Offset = "0x1BE95C8", Length = "0xC4")]
	public unsafe Task RefreshAsync()
	{
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = AsyncTaskMethodBuilder.Create();
		_003CRefreshAsync_003Ed__17 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->Start(ref stateMachine);
		AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		return ((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->Task;
	}

	[Token(Token = "0x600000E")]
	protected abstract Task InternalRefreshAsync();

	[Token(Token = "0x600000F")]
	[Address(RVA = "0x1BED9F8", Offset = "0x1BE99F8", Length = "0x1C")]
	protected void NotifyUpdated()
	{
		ServiceUpdatedEventHandler serviceUpdatedEventHandler = this.m_Updated;
		if (this.m_Updated != null)
		{
			IntPtr method_code = ((Delegate)serviceUpdatedEventHandler).method_code;
			IntPtr method = ((Delegate)serviceUpdatedEventHandler).method;
			IntPtr invoke_impl = ((Delegate)serviceUpdatedEventHandler).invoke_impl;
			// not recovered: Indirect jump: v5 @ X2_v1 (System.IntPtr) (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x6000010")]
	[Address(RVA = "0x1BEDA14", Offset = "0x1BE9A14", Length = "0x30")]
	protected static bool ShouldRetryAfterReconnect(Result resultCode)
	{
		object obj = resultCode - 3;
		bool flag = (nint)obj < 2;
		object obj2 = !flag;
		object obj3 = ~obj2;
		bool result = true;
		if (obj3 == null)
		{
			bool flag2 = resultCode == Result.AuthExpired;
			result = true;
			if (!flag2)
			{
				bool flag3 = resultCode == Result.ConnectAuthExpired;
				result = true;
				if (!flag3)
				{
					result = false;
				}
			}
		}
		return result;
	}

	[AsyncStateMachine(typeof(_003CExecuteWithAuthRetryAsync_003Ed__21<>))]
	[Token(Token = "0x6000011")]
	[Address(RVA = "0x1E655DC", Offset = "0x1E615DC", Length = "0xDC")]
	protected unsafe Task<(Result, T)> ExecuteWithAuthRetryAsync<T>(Func<ProductUserId, Task<(Result ResultCode, T Value)>> operation)
	{
		// not recovered: Method not found @3AE3E90
		// not recovered: Method not found @22DEB64
		_003CExecuteWithAuthRetryAsync_003Ed__21<PlayerAchievement> stateMachine = default;
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 8));
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 40));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 8));
		((AsyncTaskMethodBuilder<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 8));
		return (Task<(Result, T)>)(object)((AsyncTaskMethodBuilder<(Unity.IL2CPP.Metadata.__Il2CppInt32Enum, PlayerAchievement)>*)asyncTaskMethodBuilder2)->Task;
	}

	[AsyncStateMachine(typeof(_003CWhenAuthenticatedAsync_003Ed__22))]
	[Token(Token = "0x6000012")]
	[Address(RVA = "0x1BEDA44", Offset = "0x1BE9A44", Length = "0xBC")]
	protected unsafe Task WhenAuthenticatedAsync(int timeoutMs = 30000)
	{
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = AsyncTaskMethodBuilder.Create();
		_003CWhenAuthenticatedAsync_003Ed__22 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->Start(ref stateMachine);
		AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		return ((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->Task;
	}
}
