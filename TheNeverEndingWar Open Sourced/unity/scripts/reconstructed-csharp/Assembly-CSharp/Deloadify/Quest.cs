using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Oculus.Platform;
using Oculus.Platform.Models;
using UnityEngine;

namespace Deloadify;

[Token(Token = "0x2000281")]
internal static class Quest
{
	[CompilerGenerated]
	[Token(Token = "0x2000282")]
	private sealed class _003C_003Ec__DisplayClass6_0<T>
	{
		[Token(Token = "0x40018EB")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public TaskCompletionSource<T> done;

		[Token(Token = "0x600139B")]
		[Address(RVA = "0x210CC98", Offset = "0x2108C98", Length = "0x8")]
		public _003C_003Ec__DisplayClass6_0()
		{
		}

		[Token(Token = "0x600139C")]
		[Address(RVA = "0x210C938", Offset = "0x2108938", Length = "0x70")]
		internal void _003CRun_003Eb__0(Message<T> _1)
		{
			if (_1.IsError)
			{
				ApiException exception = Fail(_1);
				bool flag = ((TaskCompletionSource<System.__Canon>)(object)done).TrySetException((Exception)exception);
			}
			else
			{
				bool flag2 = ((TaskCompletionSource<System.__Canon>)(object)done).TrySetResult((System.__Canon)_1.Data);
			}
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000284")]
	private struct _003CGetProof_003Ed__2 : IAsyncStateMachine
	{
		[Token(Token = "0x40018ED")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40018EE")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		[Token(Token = "0x40018EF")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private TaskAwaiter<UserProof> _003C_003Eu__1;

		[Token(Token = "0x600139F")]
		[Address(RVA = "0x1A7F8E4", Offset = "0x1A7B8E4", Length = "0x25C")]
		private unsafe void MoveNext()
		{
			TaskAwaiter<System.__Canon> taskAwaiter;
			object obj2;
			if (_003C_003E1__state != 0)
			{
				Request<UserProof> userProof = Users.GetUserProof();
				// not recovered: Unmanaged memory load: [3CD8F80]
				object obj = 0;
				obj2 = obj;
				// not recovered: Method not found @1FBF7B0
				object obj3 = default;
				if (obj3 == null)
				{
					goto IL_0170;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj5 = default;
				object obj4 = obj5 & 1;
				bool flag = obj4 == null;
				object obj6 = !flag;
				TaskAwaiter<System.__Canon> awaiter = default;
				taskAwaiter = awaiter;
				if (obj6 == null)
				{
					_003C_003E1__state = 0;
					object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
					obj7 = awaiter;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter<UserProof>)0;
				_003C_003E1__state = -1;
				taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			}
			System.__Canon result = taskAwaiter.GetResult();
			if (result != null)
			{
				_003C_003E1__state = -2;
				AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				// not recovered: Unmanaged memory load: [v73 @ X0_v4 (System.__Canon)+10]
				((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->SetResult((System.__Canon)0);
				return;
			}
			NullReferenceException ex = new NullReferenceException();
			obj2 = 0;
			goto IL_0170;
			IL_0170:
			NullReferenceException ex2 = new NullReferenceException();
			bool flag2 = (nint)obj2 != 1;
			NullReferenceException ex3 = ex2;
			if (!flag2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj8 = 0;
				object obj10 = default;
				object obj9 = obj10;
				// not recovered: Method not found @1834088
				object obj12 = default;
				object obj11 = obj12 & 1;
				if (obj11 != null)
				{
					object obj13 = 0;
					object obj15 = default;
					object obj14 = (object)(&obj15);
					object obj16 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @18338E0
					// not recovered: Unmanaged memory load: [v234 @ X20_v7+v138 @ X22_v1*8]
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj17 = obj10;
				obj2 = 61775872 + 568;
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				NullReferenceException ex4 = default;
				ex3 = ex4;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60013A0")]
		[Address(RVA = "0x1A7FB40", Offset = "0x1A7BB40", Length = "0x68")]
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
	[Token(Token = "0x2000285")]
	private struct _003CGetUser_003Ed__1 : IAsyncStateMachine
	{
		[Token(Token = "0x40018F0")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40018F1")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		[Token(Token = "0x40018F2")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private TaskAwaiter<PlatformInitialize> _003C_003Eu__1;

		[Token(Token = "0x40018F3")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter _003C_003Eu__2;

		[Token(Token = "0x40018F4")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<User> _003C_003Eu__3;

		[Token(Token = "0x60013A1")]
		[Address(RVA = "0x1A7FBA8", Offset = "0x1A7BBA8", Length = "0x51C")]
		private unsafe void MoveNext()
		{
			TaskAwaiter awaiter = default;
			TaskAwaiter<System.__Canon> taskAwaiter;
			TaskAwaiter<System.__Canon> taskAwaiter2;
			nint num = default;
			if (_003C_003E1__state != 0)
			{
				if (_003C_003E1__state == 1)
				{
					_003C_003Eu__2 = (TaskAwaiter)0;
					_003C_003E1__state = -1;
					awaiter = _003C_003Eu__2;
					goto IL_01b0;
				}
				if (_003C_003E1__state == 2)
				{
					_003C_003Eu__3 = (TaskAwaiter<User>)0;
					_003C_003E1__state = -1;
					taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__3;
					goto IL_0252;
				}
				// not recovered: Unmanaged memory load: [3CD8FB8]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v124 @ X8_v50+98]
				object obj3 = 0;
				if (obj3 != null)
				{
					goto IL_013c;
				}
				// not recovered: Unmanaged memory load: [3CD8FA0]
				object obj4 = 0;
				object obj5 = obj4;
				// not recovered: Unmanaged memory load: [v183 @ X0_v80+98]
				object obj6 = 0;
				bool flag = obj6 == null;
				object obj7 = !flag;
				if (obj7 != null)
				{
					goto IL_00c1;
				}
				DeloadifySettings deloadifySettings = DeloadifySettings.Load();
				if ((object)deloadifySettings == null)
				{
					goto IL_04d0;
				}
				Request<PlatformInitialize> request = Core.AsyncInitialize(deloadifySettings.metaAppId);
				// not recovered: Unmanaged memory load: [3CD8FA8]
				object obj8 = 0;
				num = (nint)obj8;
				// not recovered: Method not found @1FBF7B0
				object obj9 = default;
				bool flag2 = obj9 == null;
				object obj10 = 0;
				if (flag2)
				{
					goto IL_04de;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj12 = default;
				object obj11 = obj12 & 1;
				bool flag3 = obj11 == null;
				object obj13 = !flag3;
				obj10 = 0;
				TaskAwaiter<System.__Canon> awaiter2 = default;
				taskAwaiter2 = awaiter2;
				if (obj13 == null)
				{
					_003C_003E1__state = 0;
					object obj14 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
					obj14 = awaiter2;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
					return;
				}
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter<PlatformInitialize>)0;
				_003C_003E1__state = -1;
				taskAwaiter2 = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			}
			System.__Canon result = taskAwaiter2.GetResult();
			num = unchecked((nint)null);
			goto IL_00c1;
			IL_00c1:
			// not recovered: Unmanaged memory load: [3CD8FB8]
			object obj15 = 0;
			object obj16 = obj15;
			// not recovered: Unmanaged memory load: [v192 @ X8_v44+98]
			object obj17 = 0;
			obj17 = 1;
			goto IL_013c;
			IL_04de:
			NullReferenceException ex = new NullReferenceException();
			bool flag4 = num != 1;
			NullReferenceException ex2 = ex;
			if (!flag4)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj18 = 0;
				object obj20 = default;
				object obj19 = obj20;
				// not recovered: Method not found @1834088
				object obj22 = default;
				object obj21 = obj22 & 1;
				if (obj21 != null)
				{
					object obj23 = 0;
					object obj25 = default;
					object obj24 = (object)(&obj25);
					object obj26 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @18338E0
					// not recovered: Unmanaged memory load: [v563 @ X20_v8+v398 @ X22_v1*8]
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj27 = obj20;
				num = 61776440;
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				object obj10 = 0;
				NullReferenceException ex3 = default;
				ex2 = ex3;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_013c:
			Request _ = Entitlements.IsUserEntitledToApplication();
			Task task = Run(_);
			if (task != null)
			{
				TaskAwaiter awaiter3 = task.GetAwaiter();
				if (awaiter.IsCompleted)
				{
					goto IL_01b0;
				}
				_003C_003E1__state = 1;
				object obj28 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
				obj28 = awaiter;
				// not recovered: Method not found @1833880
				AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
				return;
			}
			goto IL_04c2;
			IL_0252:
			System.__Canon result2 = taskAwaiter.GetResult();
			if (result2 != null)
			{
				ulong num2 = default;
				string result3 = num2.ToString();
				_003C_003E1__state = -2;
				AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder4 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder4)->SetResult((System.__Canon)(object)result3);
				return;
			}
			NullReferenceException ex4 = new NullReferenceException();
			num = unchecked((nint)null);
			goto IL_04b4;
			IL_04b4:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_04c2;
			IL_01b0:
			awaiter.GetResult();
			Request<User> loggedInUser = Users.GetLoggedInUser();
			// not recovered: Unmanaged memory load: [3CD8FB0]
			object obj29 = 0;
			num = (nint)obj29;
			// not recovered: Method not found @1FBF7B0
			object obj30 = default;
			if (obj30 != null)
			{
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj32 = default;
				object obj31 = obj32 & 1;
				bool flag5 = obj31 == null;
				TaskAwaiter<System.__Canon> awaiter4 = default;
				taskAwaiter = awaiter4;
				if (!flag5)
				{
					goto IL_0252;
				}
				_003C_003E1__state = 2;
				object obj33 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
				obj33 = awaiter4;
				// not recovered: Method not found @1833880
				AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder5 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder5)->AwaitUnsafeOnCompleted(ref awaiter4, ref this);
				return;
			}
			goto IL_04b4;
			IL_04c2:
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_04d0;
			IL_04d0:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_04de;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60013A2")]
		[Address(RVA = "0x1A800C4", Offset = "0x1A7C0C4", Length = "0x68")]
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
	[Token(Token = "0x2000286")]
	private struct _003CLimit_003Ed__5<T> : IAsyncStateMachine
	{
		[Token(Token = "0x40018F5")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40018F6")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

		[Token(Token = "0x40018F7")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public Task<T> task;

		[Token(Token = "0x40018F8")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private TaskAwaiter<Task> _003C_003Eu__1;

		[Token(Token = "0x40018F9")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private TaskAwaiter<T> _003C_003Eu__2;

		[Token(Token = "0x60013A3")]
		[Address(RVA = "0x21200B0", Offset = "0x211C0B0", Length = "0x464")]
		private unsafe void MoveNext()
		{
			TaskAwaiter<bool> taskAwaiter;
			nint num;
			TaskAwaiter<System.__Canon> taskAwaiter2;
			ArgumentNullException ex2 = default;
			nint num5;
			NullReferenceException ex = default;
			nint num3;
			if (_003C_003E1__state != 0)
			{
				if (_003C_003E1__state == 1)
				{
					_ = 0;
					_003C_003E1__state = -1;
					// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Quest+<Limit>d__5`1<T>)+30]
					taskAwaiter = (TaskAwaiter<bool>)0;
					goto IL_0376;
				}
				// not recovered: Unmanaged memory load: [3CE6B70]
				object obj = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				Task[] array = default;
				bool flag = array == null;
				num = 2;
				if (flag)
				{
					goto IL_04e4;
				}
				// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Quest+<Limit>d__5`1<T>)+20]
				bool flag2 = (nint)0 == 0;
				num = 2;
				if (!flag2)
				{
					nint num2 = (nint)array;
					// not recovered: Unmanaged memory load: [v195 @ X8_v47 (Il2CppClass<System.Threading.Tasks.Task[]>)+40]
					num = 0;
					// not recovered: Method not found @1833984
					bool flag3 = ex == null;
					// not recovered: Unmanaged memory load: [v195 @ X8_v47 (Il2CppClass<System.Threading.Tasks.Task[]>)+40]
					num3 = 0;
					if (flag3)
					{
						goto IL_0524;
					}
				}
				if (array.Length == 0)
				{
					goto IL_04f2;
				}
				object obj2 = array + 32;
				// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Quest+<Limit>d__5`1<T>)+20]
				obj2 = 0;
				// not recovered: Method not found @1833880
				Task task = Task.Delay(30000);
				bool flag4 = task == null;
				num = unchecked((nint)null);
				if (!flag4)
				{
					nint num4 = (nint)array;
					// not recovered: Unmanaged memory load: [v472 @ X8_v46 (Il2CppClass<System.Threading.Tasks.Task[]>)+40]
					num = 0;
					// not recovered: Method not found @1833984
					bool flag5 = ex2 == null;
					// not recovered: Unmanaged memory load: [v472 @ X8_v46 (Il2CppClass<System.Threading.Tasks.Task[]>)+40]
					num5 = 0;
					if (flag5)
					{
						goto IL_0541;
					}
				}
				object obj3 = array.Length & 0xFFFFFFFEL;
				if (obj3 == null)
				{
					goto IL_0500;
				}
				object obj4 = array + 40;
				obj4 = task;
				// not recovered: Method not found @1833880
				Task<Task> task2 = Task.WhenAny(array);
				bool flag6 = task2 == null;
				num = unchecked((nint)null);
				if (flag6)
				{
					goto IL_050e;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj6 = default;
				object obj5 = obj6 & 1;
				bool flag7 = obj5 == null;
				TaskAwaiter<System.__Canon> awaiter = default;
				taskAwaiter2 = awaiter;
				if (flag7)
				{
					_003C_003E1__state = 0;
					object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
					obj7 = awaiter;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<bool>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref System.Runtime.CompilerServices.Unsafe.As<_003CLimit_003Ed__5<T>, _003CLimit_003Ed__5<bool>>(ref this));
					return;
				}
			}
			else
			{
				_ = 0;
				_003C_003E1__state = -1;
				// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Quest+<Limit>d__5`1<T>)+28]
				taskAwaiter2 = (TaskAwaiter<System.__Canon>)0;
			}
			System.__Canon result = taskAwaiter2.GetResult();
			// not recovered: Unmanaged memory load: [this @ X0 (Deloadify.Quest+<Limit>d__5`1<T>)+20]
			if (result == null)
			{
				bool flag8 = result == null;
				num = unchecked((nint)null);
				if (!flag8)
				{
					// not recovered: Method not found @23A211C
					// not recovered: Method not found @2380FC0
					object obj9 = default;
					object obj8 = obj9 & 1;
					bool flag9 = obj8 == null;
					TaskAwaiter<bool> awaiter2 = default;
					taskAwaiter = awaiter2;
					if (!flag9)
					{
						goto IL_0376;
					}
					_003C_003E1__state = 1;
					object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
					obj10 = awaiter2;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<bool>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter2, ref System.Runtime.CompilerServices.Unsafe.As<_003CLimit_003Ed__5<T>, _003CLimit_003Ed__5<bool>>(ref this));
					return;
				}
			}
			else
			{
				// not recovered: Method not found @18338E0
				string text = default;
				ApiException ex3 = new ApiException(0L, text);
				// not recovered: Method not found @18338E0
				ArgumentNullException ex4 = new ArgumentNullException();
				string text2 = text;
				IntPtr intPtr = default;
				num = intPtr;
			}
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_04e4;
			IL_0500:
			IndexOutOfRangeException ex6 = new IndexOutOfRangeException();
			goto IL_050e;
			IL_04e4:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_04f2;
			IL_0524:
			// not recovered: Method not found @1833D8C
			ex2 = new ArgumentNullException();
			num5 = unchecked((nint)null);
			goto IL_0541;
			IL_04f2:
			IndexOutOfRangeException ex8 = new IndexOutOfRangeException();
			goto IL_0500;
			IL_050e:
			ex = new NullReferenceException();
			num3 = num;
			goto IL_0524;
			IL_0376:
			bool result2 = taskAwaiter.GetResult();
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<bool>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder3)->SetResult(result2);
			return;
			IL_0541:
			// not recovered: Method not found @1833D8C
			ArgumentNullException ex9 = new ArgumentNullException();
			object obj11 = 0;
			ArgumentNullException ex10 = ex9;
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60013A4")]
		[Address(RVA = "0x2120514", Offset = "0x211C514", Length = "0x4C")]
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

	[Token(Token = "0x40018E9")]
	private static bool ready;

	[Token(Token = "0x40018EA")]
	private const int Seconds = 30;

	[AsyncStateMachine(typeof(_003CGetUser_003Ed__1))]
	[Token(Token = "0x6001394")]
	[Address(RVA = "0x1A7C618", Offset = "0x1A78618", Length = "0xC8")]
	public unsafe static Task<string> GetUser()
	{
		// not recovered: Method not found @22DEB64
		_003CGetUser_003Ed__1 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<string>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[AsyncStateMachine(typeof(_003CGetProof_003Ed__2))]
	[Token(Token = "0x6001395")]
	[Address(RVA = "0x1A7C6E0", Offset = "0x1A786E0", Length = "0xC4")]
	public unsafe static Task<string> GetProof()
	{
		// not recovered: Method not found @22DEB64
		_003CGetProof_003Ed__2 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<string>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[Token(Token = "0x6001396")]
	[Address(RVA = "0x1A7B20C", Offset = "0x1A7720C", Length = "0x50")]
	public static Task<string> Attest(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD8D90]
		object obj = 0;
		Request<string> integrityToken = DeviceApplicationIntegrity.GetIntegrityToken(_1);
		// not recovered: Method not found @1FBF7B0
		Task<string> result = default;
		return result;
	}

	[AsyncStateMachine(typeof(_003CLimit_003Ed__5<>))]
	[Token(Token = "0x6001397")]
	[Address(RVA = "0x1FBF31C", Offset = "0x1FBB31C", Length = "0xC0")]
	internal unsafe static Task<T> Limit<T>(Task<T> _1)
	{
		// not recovered: Method not found @22DEB64
		_003CLimit_003Ed__5<bool> stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<bool>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<bool>)((nint)(&stateMachine) | (nint)8);
		return (Task<T>)(object)((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder2)->Task;
	}

	[Token(Token = "0x6001398")]
	[Address(RVA = "0x1FBF7B0", Offset = "0x1FBB7B0", Length = "0xD4")]
	private static Task<T> Run<T>(Request<T> _1)
	{
		object CS_0024_003C_003E8__locals4 = null;
		// not recovered: Method not found @210CC98
		TaskCompletionSource<System.__Canon> taskCompletionSource = new TaskCompletionSource<System.__Canon>();
		taskCompletionSource._002Ector();
		if (CS_0024_003C_003E8__locals4 != null)
		{
			object obj = CS_0024_003C_003E8__locals4 + 16;
			obj = taskCompletionSource;
			// not recovered: Method not found @1833880
			Message<System.__Canon>.Callback callback = [Token(Token = "0x600139C")] [Address(RVA = "0x210C938", Offset = "0x2108938", Length = "0x70")] (Message<T> message) =>
			{
				if (message.IsError)
				{
					ApiException exception = Fail(message);
					bool flag = ((TaskCompletionSource<System.__Canon>)(object)((_003C_003Ec__DisplayClass6_0<T>)CS_0024_003C_003E8__locals4).done).TrySetException((Exception)exception);
				}
				else
				{
					bool flag2 = ((TaskCompletionSource<System.__Canon>)(object)((_003C_003Ec__DisplayClass6_0<T>)CS_0024_003C_003E8__locals4).done).TrySetResult((System.__Canon)message.Data);
				}
			};
			if (_1 != null)
			{
				Request<System.__Canon> request = ((Request<System.__Canon>)(object)_1).OnComplete(callback);
				object obj2 = obj;
				if (obj != null)
				{
					// not recovered: Unmanaged memory load: [v73 @ X8_v9+10]
					return (Task<T>)(object)Limit((Task<System.__Canon>)0);
				}
			}
		}
		return (Task<T>)(object)new NullReferenceException();
	}

	[Token(Token = "0x6001399")]
	[Address(RVA = "0x1A7F64C", Offset = "0x1A7B64C", Length = "0x138")]
	private static Task Run(Request _1)
	{
		// not recovered: Unmanaged memory load: [3CD8F48]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8F50]
		object obj2 = 0;
		object obj3 = new object();
		TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>();
		taskCompletionSource._002Ector();
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CD8F60]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [3CD8F70]
			object obj5 = 0;
			object obj6 = obj3 + 16;
			obj6 = taskCompletionSource;
			// not recovered: Method not found @1833880
			Message.Callback callback = new Message.Callback(obj3, (IntPtr)obj5);
			if (_1 != null)
			{
				Request request = _1.OnComplete(callback);
				object obj7 = obj6;
				if (obj6 != null)
				{
					// not recovered: Unmanaged memory load: [3CD8F68]
					object obj8 = 0;
					// not recovered: Method not found @1FBF31C
					Task result = default;
					return result;
				}
			}
		}
		return (Task)(object)new NullReferenceException();
	}

	[Token(Token = "0x600139A")]
	[Address(RVA = "0x1A7F78C", Offset = "0x1A7B78C", Length = "0xEC")]
	private static ApiException Fail(Message _1)
	{
		if (_1 != null)
		{
			nint num = (nint)_1;
			// not recovered: Indirect call: [v41 @ X8_v4 (Il2CppClass<Oculus.Platform.Message>)+520] (should have been resolved before IL gen)
			object obj = default;
			if (obj != null)
			{
				// not recovered: Unmanaged memory load: [3CD8E28]
				object obj2 = 0;
				// not recovered: Unmanaged memory load: [3CD8718]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [3CD87C0]
				object _2 = 0;
				// not recovered: Unmanaged memory load: [v45 @ X0_v5+18]
				string message = (string)obj2 + (string)0;
				Debug.LogWarning(message);
				return new ApiException(0L, (string)_2);
			}
		}
		return (ApiException)(object)new NullReferenceException();
	}
}
