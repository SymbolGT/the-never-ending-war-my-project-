using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Epic.OnlineServices;
using Epic.OnlineServices.Connect;
using PlayEveryWare.EpicOnlineServices;
using UnityEngine;

namespace Deloadify;

[Token(Token = "0x200023E")]
internal static class EpicLogin
{
	[Serializable]
	[Token(Token = "0x200023F")]
	private class LinkBody
	{
		[Token(Token = "0x40017C9")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string token;

		[Token(Token = "0x40017CA")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public string playerId;

		[Token(Token = "0x60012C7")]
		[Address(RVA = "0x1A6EAC0", Offset = "0x1A6AAC0", Length = "0x8")]
		public LinkBody()
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000243")]
	private struct _003CConnect_003Ed__9 : IAsyncStateMachine
	{
		[Token(Token = "0x40017CE")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40017CF")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<ProductUserId> _003C_003Et__builder;

		[Token(Token = "0x40017D0")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string token;

		[Token(Token = "0x40017D1")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private LoginCallbackInfo _003Cresult_003E5__2;

		[Token(Token = "0x40017D2")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x48")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x40017D3")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x50")]
		private TaskAwaiter<LoginCallbackInfo> _003C_003Eu__2;

		[Token(Token = "0x40017D4")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x58")]
		private TaskAwaiter<bool> _003C_003Eu__3;

		[Token(Token = "0x40017D5")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x60")]
		private TaskAwaiter<ProductUserId> _003C_003Eu__4;

		[Token(Token = "0x60012CE")]
		[Address(RVA = "0x1A6EB84", Offset = "0x1A6AB84", Length = "0x6CC")]
		private unsafe void MoveNext()
		{
			TaskAwaiter<bool> taskAwaiter;
			TaskAwaiter<System.__Canon> taskAwaiter3;
			TaskAwaiter awaiter = default;
			TaskAwaiter<LoginCallbackInfo> taskAwaiter2;
			LoginCallbackInfo loginCallbackInfo;
			if (_003C_003E1__state > 1)
			{
				if (_003C_003E1__state == 2)
				{
					_003C_003Eu__3 = (TaskAwaiter<bool>)0;
					_003C_003E1__state = -1;
					loginCallbackInfo = (LoginCallbackInfo)0;
					taskAwaiter = _003C_003Eu__3;
					goto IL_03a2;
				}
				if (_003C_003E1__state == 3)
				{
					_003C_003Eu__2 = (TaskAwaiter<LoginCallbackInfo>)0;
					_003C_003E1__state = -1;
					taskAwaiter2 = _003C_003Eu__2;
					goto IL_0473;
				}
				if (_003C_003E1__state == 4)
				{
					_003C_003Eu__4 = (TaskAwaiter<ProductUserId>)0;
					_003C_003E1__state = -1;
					taskAwaiter3 = (TaskAwaiter<System.__Canon>)_003C_003Eu__4;
					goto IL_0587;
				}
			}
			else
			{
				if (_003C_003E1__state == 0)
				{
					_003C_003Eu__1 = (TaskAwaiter)0;
					_003C_003E1__state = -1;
					awaiter = _003C_003Eu__1;
					goto IL_01e7;
				}
				if (_003C_003E1__state == 1)
				{
					_003C_003Eu__2 = (TaskAwaiter<LoginCallbackInfo>)0;
					_003C_003E1__state = -1;
					taskAwaiter2 = _003C_003Eu__2;
					goto IL_0292;
				}
			}
			Task task = WaitForEpic();
			bool flag = task == null;
			loginCallbackInfo = (LoginCallbackInfo)0;
			if (!flag)
			{
				TaskAwaiter awaiter2 = task.GetAwaiter();
				if (awaiter.IsCompleted)
				{
					goto IL_01e7;
				}
				_003C_003E1__state = 0;
				object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 72));
				obj = awaiter;
				// not recovered: Method not found @1833880
				AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
				return;
			}
			goto IL_082c;
			IL_04be:
			Result _ = (Result)_003Cresult_003E5__2;
			if (_003Cresult_003E5__2 != (LoginCallbackInfo)(object)0)
			{
				if (_003Cresult_003E5__2 != (LoginCallbackInfo)(object)3)
				{
					goto IL_07ec;
				}
				// not recovered: Unmanaged memory load: [v35 @ X0_v1 (Deloadify.EpicLogin+<Connect>d__9)+40]
				Task<ProductUserId> task2 = Create((ContinuanceToken)0);
				if (task2 != null)
				{
					// not recovered: Method not found @23A211C
					// not recovered: Method not found @2380FC0
					object obj3 = default;
					object obj2 = obj3 & 1;
					bool flag2 = obj2 == null;
					TaskAwaiter<System.__Canon> awaiter3 = default;
					taskAwaiter3 = awaiter3;
					if (!flag2)
					{
						goto IL_0587;
					}
					_003C_003E1__state = 4;
					object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 96));
					obj4 = awaiter3;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
					return;
				}
				goto IL_081e;
			}
			// not recovered: Unmanaged memory load: [v35 @ X0_v1 (Deloadify.EpicLogin+<Connect>d__9)+38]
			System.__Canon result = (System.__Canon)0;
			goto IL_05b6;
			IL_082c:
			NullReferenceException ex = new NullReferenceException();
			goto IL_083a;
			IL_03a2:
			bool result2 = taskAwaiter.GetResult();
			bool flag3 = !result2;
			nint num = unchecked((nint)null);
			if (flag3)
			{
				goto IL_04be;
			}
			Task<LoginCallbackInfo> _2 = Enter(token);
			// not recovered: Unmanaged memory load: [3CD87F0]
			object obj5 = 0;
			num = (nint)obj5;
			Task<LoginCallbackInfo> task3 = Quest.Limit(_2);
			if (task3 != null)
			{
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj7 = default;
				object obj6 = obj7 & 1;
				bool flag4 = obj6 == null;
				TaskAwaiter<LoginCallbackInfo> awaiter4 = default;
				taskAwaiter2 = awaiter4;
				if (!flag4)
				{
					goto IL_0473;
				}
				_003C_003E1__state = 3;
				object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 80));
				obj8 = awaiter4;
				// not recovered: Method not found @1833880
				AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->AwaitUnsafeOnCompleted(ref awaiter4, ref this);
				return;
			}
			goto IL_0848;
			IL_083a:
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_0848;
			IL_05b6:
			DateTime utcNow = DateTime.UtcNow;
			// not recovered: Unmanaged memory load: [A1D1F8]
			DateTime dateTime2 = default;
			DateTime dateTime = dateTime2.AddMinutes(0.0);
			// not recovered: Unmanaged memory load: [3CD8748]
			object obj9 = 0;
			object obj10 = obj9;
			// not recovered: Unmanaged memory load: [v574 @ X8_v11+98]
			object obj11 = 0;
			obj11 = dateTime;
			_003C_003E1__state = -2;
			_003Cresult_003E5__2 = (LoginCallbackInfo)0;
			int num2 = 0;
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder4 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder4)->SetResult(result);
			return;
			IL_0292:
			LoginCallbackInfo result3 = taskAwaiter2.GetResult();
			LoginCallbackInfo loginCallbackInfo2 = default;
			_003Cresult_003E5__2 = loginCallbackInfo2;
			object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
			// not recovered: Method not found @1833880
			bool flag5 = _003Cresult_003E5__2 != (LoginCallbackInfo)(object)3;
			object obj14 = default;
			object obj13 = obj14;
			loginCallbackInfo = loginCallbackInfo2;
			num = unchecked((nint)null);
			if (flag5)
			{
				goto IL_04be;
			}
			// not recovered: Unmanaged memory load: [v35 @ X0_v1 (Deloadify.EpicLogin+<Connect>d__9)+40]
			Task<bool> task4 = Link((ContinuanceToken)0);
			bool flag6 = task4 == null;
			obj13 = obj14;
			loginCallbackInfo = loginCallbackInfo2;
			num = unchecked((nint)null);
			if (!flag6)
			{
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj16 = default;
				object obj15 = obj16 & 1;
				bool flag7 = obj15 == null;
				obj13 = obj14;
				loginCallbackInfo = loginCallbackInfo2;
				TaskAwaiter<bool> awaiter5 = default;
				taskAwaiter = awaiter5;
				if (!flag7)
				{
					goto IL_03a2;
				}
				_003C_003E1__state = 2;
				object obj17 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 88));
				obj17 = awaiter5;
				// not recovered: Method not found @1833880
				AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder5 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder5)->AwaitUnsafeOnCompleted(ref awaiter5, ref this);
				return;
			}
			goto IL_083a;
			IL_081e:
			NullReferenceException ex3 = new NullReferenceException();
			goto IL_082c;
			IL_0587:
			System.__Canon result4 = taskAwaiter3.GetResult();
			result = result4;
			goto IL_05b6;
			IL_07ec:
			ApiException ex4 = Fail(_);
			// not recovered: Method not found @18338E0
			ArgumentNullException ex5 = new ArgumentNullException();
			IntPtr intPtr = default;
			num = intPtr;
			goto IL_081e;
			IL_01e7:
			awaiter.GetResult();
			Task<LoginCallbackInfo> _3 = Enter(token);
			// not recovered: Unmanaged memory load: [3CD87F0]
			object obj18 = 0;
			num = (nint)obj18;
			Task<LoginCallbackInfo> task5 = Quest.Limit(_3);
			if (task5 != null)
			{
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj20 = default;
				object obj19 = obj20 & 1;
				bool flag8 = obj19 == null;
				TaskAwaiter<LoginCallbackInfo> awaiter6 = default;
				taskAwaiter2 = awaiter6;
				if (!flag8)
				{
					goto IL_0292;
				}
				_003C_003E1__state = 1;
				object obj21 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 80));
				obj21 = awaiter6;
				// not recovered: Method not found @1833880
				AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder6 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder6)->AwaitUnsafeOnCompleted(ref awaiter6, ref this);
				return;
			}
			NullReferenceException ex6 = new NullReferenceException();
			loginCallbackInfo = (LoginCallbackInfo)0;
			_ = (Result)ex6;
			goto IL_07ec;
			IL_0848:
			NullReferenceException ex7 = new NullReferenceException();
			bool flag9 = num != 1;
			NullReferenceException ex8 = ex7;
			if (!flag9)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj22 = 0;
				object obj24 = default;
				object obj23 = obj24;
				// not recovered: Method not found @1834088
				object obj26 = default;
				object obj25 = obj26 & 1;
				if (obj25 != null)
				{
					object obj27 = 0;
					object obj29 = default;
					object obj28 = (object)(&obj29);
					object obj30 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					_003Cresult_003E5__2 = (LoginCallbackInfo)0;
					int num3 = 0;
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @18338E0
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder7 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Unmanaged memory load: [v803 @ X20_v8+v657 @ X22_v1*8]
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder7)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj31 = obj24;
				num = 61776440;
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				NullReferenceException ex9 = default;
				ex8 = ex9;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_0473:
			LoginCallbackInfo result5 = taskAwaiter2.GetResult();
			LoginCallbackInfo loginCallbackInfo3 = default;
			_003Cresult_003E5__2 = loginCallbackInfo3;
			object obj32 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
			// not recovered: Method not found @1833880
			obj13 = obj14;
			loginCallbackInfo = loginCallbackInfo3;
			num = unchecked((nint)null);
			goto IL_04be;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60012CF")]
		[Address(RVA = "0x1A6F250", Offset = "0x1A6B250", Length = "0x68")]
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
	[Token(Token = "0x2000244")]
	private struct _003CCreate_003Ed__12 : IAsyncStateMachine
	{
		[Token(Token = "0x40017D6")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40017D7")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<ProductUserId> _003C_003Et__builder;

		[Token(Token = "0x40017D8")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public ContinuanceToken token;

		[Token(Token = "0x40017D9")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter<CreateUserCallbackInfo> _003C_003Eu__1;

		[Token(Token = "0x60012D0")]
		[Address(RVA = "0x1A6F2B8", Offset = "0x1A6B2B8", Length = "0x3B8")]
		private unsafe void MoveNext()
		{
			TaskAwaiter<CreateUserCallbackInfo> taskAwaiter;
			object obj5;
			if (_003C_003E1__state != 0)
			{
				// not recovered: Unmanaged memory load: [3CD8838]
				object obj = 0;
				object obj2 = new object();
				// not recovered: Unmanaged memory load: [3CD8828]
				object obj3 = 0;
				TaskCompletionSource<CreateUserCallbackInfo> taskCompletionSource = new TaskCompletionSource<CreateUserCallbackInfo>();
				// not recovered: Unmanaged memory load: [3CD8820]
				object obj4 = 0;
				obj5 = obj4;
				if (obj2 == null)
				{
					goto IL_0303;
				}
				object obj6 = obj2 + 16;
				obj6 = taskCompletionSource;
				// not recovered: Method not found @1833880
				EOSManager.EOSSingleton instance = EOSManager.Instance;
				// not recovered: Unmanaged memory load: [3CD8810]
				object obj7 = 0;
				object obj8 = default;
				EOSManager.OnCreateConnectUserCallback onCreateConnectUserCallback = new EOSManager.OnCreateConnectUserCallback(obj2, (IntPtr)obj8);
				// not recovered: Unmanaged memory load: [3CD8830]
				obj8 = 0;
				bool flag = instance == null;
				object obj9 = 0;
				EOSManager.OnCreateConnectUserCallback onCreateConnectUserCallback2 = (EOSManager.OnCreateConnectUserCallback)obj8;
				obj5 = obj2;
				if (flag)
				{
					goto IL_0311;
				}
				instance.CreateConnectUserWithContinuanceToken(token, onCreateConnectUserCallback);
				object obj10 = obj6;
				bool flag2 = obj6 == null;
				obj9 = 0;
				onCreateConnectUserCallback2 = onCreateConnectUserCallback;
				obj5 = token;
				if (flag2)
				{
					goto IL_031f;
				}
				// not recovered: Unmanaged memory load: [3CD8818]
				object obj11 = 0;
				obj5 = obj11;
				// not recovered: Unmanaged memory load: [v89 @ X8_v36+10]
				Task<CreateUserCallbackInfo> task = Quest.Limit((Task<CreateUserCallbackInfo>)0);
				bool flag3 = task == null;
				obj9 = 0;
				onCreateConnectUserCallback2 = onCreateConnectUserCallback;
				if (flag3)
				{
					goto IL_032d;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj13 = default;
				object obj12 = obj13 & 1;
				bool flag4 = obj12 == null;
				object obj14 = !flag4;
				TaskAwaiter<CreateUserCallbackInfo> awaiter = default;
				taskAwaiter = awaiter;
				obj9 = 0;
				onCreateConnectUserCallback2 = onCreateConnectUserCallback;
				if (obj14 == null)
				{
					_003C_003E1__state = 0;
					object obj15 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
					obj15 = awaiter;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter<CreateUserCallbackInfo>)0;
				_003C_003E1__state = -1;
				taskAwaiter = _003C_003Eu__1;
			}
			CreateUserCallbackInfo result = taskAwaiter.GetResult();
			Result result2 = default;
			bool flag5 = result2 == Result.Success;
			object obj16 = !flag5;
			if (obj16 == null)
			{
				_003C_003E1__state = -2;
				AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				System.__Canon result3 = default;
				((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->SetResult(result3);
				return;
			}
			ApiException ex = Fail(result2);
			// not recovered: Method not found @18338E0
			ArgumentNullException ex2 = new ArgumentNullException();
			object obj17 = default;
			obj5 = obj17;
			goto IL_0303;
			IL_0311:
			NullReferenceException ex3 = new NullReferenceException();
			goto IL_031f;
			IL_031f:
			NullReferenceException ex4 = new NullReferenceException();
			goto IL_032d;
			IL_032d:
			NullReferenceException ex5 = new NullReferenceException();
			bool flag6 = (nint)obj5 != 1;
			NullReferenceException ex6 = ex5;
			if (!flag6)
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
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @18338E0
					// not recovered: Unmanaged memory load: [v372 @ X20_v10+v212 @ X22_v3*8]
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj27 = obj20;
				obj5 = 61775872 + 568;
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				EOSManager.OnCreateConnectUserCallback onCreateConnectUserCallback2 = null;
				NullReferenceException ex7 = default;
				ex6 = ex7;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_0303:
			NullReferenceException ex8 = new NullReferenceException();
			goto IL_0311;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60012D1")]
		[Address(RVA = "0x1A6F670", Offset = "0x1A6B670", Length = "0x68")]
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
	[Token(Token = "0x2000245")]
	private struct _003CLink_003Ed__11 : IAsyncStateMachine
	{
		[Token(Token = "0x40017DA")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40017DB")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		[Token(Token = "0x40017DC")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public ContinuanceToken token;

		[Token(Token = "0x40017DD")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter<LinkAccountCallbackInfo> _003C_003Eu__1;

		[Token(Token = "0x60012D2")]
		[Address(RVA = "0x1A6F6D8", Offset = "0x1A6B6D8", Length = "0x4C0")]
		private unsafe void MoveNext()
		{
			TaskAwaiter<LinkAccountCallbackInfo> taskAwaiter;
			Handle handle;
			if (_003C_003E1__state != 0)
			{
				// not recovered: Unmanaged memory load: [3CD8880]
				object obj = 0;
				object obj2 = new object();
				EOSManager.EOSSingleton instance = EOSManager.Instance;
				if (instance == null)
				{
					NullReferenceException ex = new NullReferenceException();
					handle = null;
					goto IL_03b5;
				}
				// not recovered: Unmanaged memory load: [3CD8890]
				object obj3 = 0;
				object obj4 = obj3;
				// not recovered: Unmanaged memory load: [v312 @ X0_v61+98]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v226 @ X8_v40+10]
				bool flag = (Handle)0 == null;
				bool flag2 = !flag;
				object obj6 = !flag2;
				if (obj6 == null)
				{
					// not recovered: Unmanaged memory load: [v226 @ X8_v40+10]
					bool flag3 = (nint)0 == 0;
					nint num = 0;
					handle = null;
					if (flag3)
					{
						goto IL_03b5;
					}
					// not recovered: Unmanaged memory load: [v226 @ X8_v40+10]
					if (((ProductUserId)0).IsValid())
					{
						// not recovered: Unmanaged memory load: [3CD8870]
						object obj7 = 0;
						TaskCompletionSource<LinkAccountCallbackInfo> taskCompletionSource = new TaskCompletionSource<LinkAccountCallbackInfo>();
						// not recovered: Unmanaged memory load: [3CD8868]
						object obj8 = 0;
						handle = (Handle)obj8;
						bool flag4 = obj2 == null;
						num = 0;
						if (flag4)
						{
							goto IL_03c3;
						}
						object obj9 = obj2 + 16;
						obj9 = taskCompletionSource;
						// not recovered: Method not found @1833880
						EOSManager.EOSSingleton instance2 = EOSManager.Instance;
						// not recovered: Unmanaged memory load: [3CD8858]
						object obj10 = 0;
						object obj11 = default;
						EOSManager.OnConnectLinkExternalAccountCallback onConnectLinkExternalAccountCallback = new EOSManager.OnConnectLinkExternalAccountCallback(obj2, (IntPtr)obj11);
						// not recovered: Unmanaged memory load: [3CD8878]
						obj11 = 0;
						num = (nint)obj11;
						bool flag5 = instance2 == null;
						object obj12 = 0;
						handle = (Handle)obj2;
						if (flag5)
						{
							goto IL_03d1;
						}
						instance2.ConnectLinkExternalAccountWithContinuanceToken(token, onConnectLinkExternalAccountCallback);
						object obj13 = obj9;
						bool flag6 = obj9 == null;
						obj12 = 0;
						num = (nint)onConnectLinkExternalAccountCallback;
						handle = token;
						if (flag6)
						{
							goto IL_03df;
						}
						// not recovered: Unmanaged memory load: [3CD8860]
						object obj14 = 0;
						handle = (Handle)obj14;
						// not recovered: Unmanaged memory load: [v89 @ X8_v49+10]
						Task<LinkAccountCallbackInfo> task = Quest.Limit((Task<LinkAccountCallbackInfo>)0);
						bool flag7 = task == null;
						obj12 = 0;
						num = (nint)onConnectLinkExternalAccountCallback;
						if (flag7)
						{
							goto IL_03ed;
						}
						// not recovered: Method not found @23A211C
						// not recovered: Method not found @2380FC0
						object obj16 = default;
						object obj15 = obj16 & 1;
						bool flag8 = obj15 == null;
						object obj17 = !flag8;
						TaskAwaiter<LinkAccountCallbackInfo> awaiter = default;
						taskAwaiter = awaiter;
						if (obj17 == null)
						{
							_003C_003E1__state = 0;
							object obj18 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
							obj18 = awaiter;
							// not recovered: Method not found @1833880
							AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<bool>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0582;
					}
				}
				goto IL_0373;
			}
			_003C_003Eu__1 = (TaskAwaiter<LinkAccountCallbackInfo>)0;
			_003C_003E1__state = -1;
			taskAwaiter = _003C_003Eu__1;
			goto IL_0582;
			IL_05ac:
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<bool>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			bool result;
			((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder2)->SetResult(result);
			return;
			IL_03c3:
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_03d1;
			IL_0373:
			result = false;
			goto IL_05ac;
			IL_03d1:
			NullReferenceException ex3 = new NullReferenceException();
			goto IL_03df;
			IL_03df:
			NullReferenceException ex4 = new NullReferenceException();
			goto IL_03ed;
			IL_03b5:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_03c3;
			IL_0582:
			LinkAccountCallbackInfo result2 = taskAwaiter.GetResult();
			object obj19 = default;
			if (obj19 != null)
			{
				string text = ((Enum)(&obj19)).ToString();
				// not recovered: Unmanaged memory load: [3CD8888]
				object obj20 = 0;
				string message = (string)obj20 + text;
				Debug.LogWarning(message);
				goto IL_0373;
			}
			result = true;
			goto IL_05ac;
			IL_03ed:
			NullReferenceException ex6 = new NullReferenceException();
			bool flag9 = (nint)handle != 1;
			NullReferenceException ex7 = ex6;
			if (!flag9)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj21 = 0;
				object obj23 = default;
				object obj22 = obj23;
				// not recovered: Method not found @1834088
				object obj25 = default;
				object obj24 = obj25 & 1;
				if (obj24 != null)
				{
					object obj26 = 0;
					object obj28 = default;
					object obj27 = (object)(&obj28);
					object obj29 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<bool>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @18338E0
					// not recovered: Unmanaged memory load: [v464 @ X20_v15+v280 @ X22_v7*8]
					((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder3)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj30 = obj23;
				handle = (Handle)(61775872 + 568);
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				nint num = 0;
				NullReferenceException ex8 = default;
				ex7 = ex8;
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
		[Token(Token = "0x60012D3")]
		[Address(RVA = "0x1A6FB98", Offset = "0x1A6BB98", Length = "0x68")]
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
	[Token(Token = "0x2000246")]
	private struct _003CRenew_003Ed__8 : IAsyncStateMachine
	{
		[Token(Token = "0x40017DE")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40017DF")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40017E0")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string token;

		[Token(Token = "0x40017E1")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter<ProductUserId> _003C_003Eu__1;

		[Token(Token = "0x60012D4")]
		[Address(RVA = "0x1A6FC00", Offset = "0x1A6BC00", Length = "0x270")]
		private unsafe void MoveNext()
		{
			TaskAwaiter<System.__Canon> taskAwaiter;
			if (_003C_003E1__state != 0)
			{
				DateTime utcNow = DateTime.UtcNow;
				// not recovered: Unmanaged memory load: [3CD8748]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v85 @ X8_v15+98]
				object obj3 = 0;
				DateTime dateTime = (DateTime)obj3;
				bool flag = utcNow < (DateTime)obj3;
				bool flag2 = !flag;
				object obj4 = !flag2;
				if (obj4 != null)
				{
					goto IL_0179;
				}
				Task<ProductUserId> task = Connect(token);
				if (task == null)
				{
					NullReferenceException ex = new NullReferenceException();
					bool flag3 = (nint)obj3 != 1;
					object obj5 = 0;
					NullReferenceException ex2 = ex;
					if (!flag3)
					{
						// not recovered: Method not found @3AE3D70
						// not recovered: Unmanaged memory load: [3CD4FE8]
						object obj6 = 0;
						object obj8 = default;
						object obj7 = obj8;
						// not recovered: Method not found @1834088
						object obj10 = default;
						object obj9 = obj10 & 1;
						if (obj9 != null)
						{
							object obj11 = 0;
							object obj13 = default;
							object obj12 = (object)(&obj13);
							object obj14 = 0;
							// not recovered: Method not found @3AE3D80
							_003C_003E1__state = -2;
							AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							// not recovered: Method not found @18338E0
							// not recovered: Unmanaged memory load: [v246 @ X20_v10+v140 @ X22_v3*8]
							((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetException((Exception)0);
							return;
						}
						// not recovered: Method not found @3AE3E10
						object obj15 = obj8;
						dateTime = (DateTime)(61775872 + 568);
						// not recovered: Method not found @3AE3E20
						// not recovered: Method not found @3AE3D80
						obj5 = 0;
						NullReferenceException ex3 = default;
						ex2 = ex3;
					}
					// not recovered: Method not found @1924FDC
					// not recovered: Method not found @15D4904
					return;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj17 = default;
				object obj16 = obj17 & 1;
				bool flag4 = obj16 == null;
				object obj18 = !flag4;
				TaskAwaiter<System.__Canon> awaiter = default;
				taskAwaiter = awaiter;
				if (obj18 == null)
				{
					_003C_003E1__state = 0;
					object obj19 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
					obj19 = awaiter;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter<ProductUserId>)0;
				_003C_003E1__state = -1;
				taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			}
			System.__Canon result = taskAwaiter.GetResult();
			goto IL_0179;
			IL_0179:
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
		[Token(Token = "0x60012D5")]
		[Address(RVA = "0x1A6FE70", Offset = "0x1A6BE70", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine _1)
		{
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetStateMachine(_1);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000247")]
	private struct _003CUse_003Ed__7 : IAsyncStateMachine
	{
		[Token(Token = "0x40017E2")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40017E3")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		[Token(Token = "0x40017E4")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string token;

		[Token(Token = "0x40017E5")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public string session;

		[Token(Token = "0x40017E6")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<ProductUserId> _003C_003Eu__1;

		[Token(Token = "0x40017E7")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter<LinkBody> _003C_003Eu__2;

		[Token(Token = "0x60012D6")]
		[Address(RVA = "0x1A6FED8", Offset = "0x1A6BED8", Length = "0x3E8")]
		private unsafe void MoveNext()
		{
			TaskAwaiter<System.__Canon> taskAwaiter;
			TaskAwaiter<System.__Canon> taskAwaiter2;
			if (_003C_003E1__state != 0)
			{
				if (_003C_003E1__state == 1)
				{
					_003C_003Eu__2 = (TaskAwaiter<LinkBody>)0;
					_003C_003E1__state = -1;
					taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__2;
					goto IL_0211;
				}
				Task<ProductUserId> task = Connect(token);
				if (task == null)
				{
					goto IL_0345;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj2 = default;
				object obj = obj2 & 1;
				bool flag = obj == null;
				TaskAwaiter<System.__Canon> awaiter = default;
				taskAwaiter2 = awaiter;
				if (flag)
				{
					_003C_003E1__state = 0;
					object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
					obj3 = awaiter;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter<ProductUserId>)0;
				_003C_003E1__state = -1;
				taskAwaiter2 = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			}
			System.__Canon result = taskAwaiter2.GetResult();
			// not recovered: Unmanaged memory load: [3CD8748]
			object obj4 = 0;
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [v202 @ X8_v25+98]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v202 @ X8_v25+98]
			object obj7 = (nint)0 + (nint)8;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD88C0]
			object obj8 = 0;
			object obj9 = new object();
			string text = CopyToken((ProductUserId)(object)result);
			bool flag2 = obj9 == null;
			string text2 = text;
			if (flag2)
			{
				goto IL_0321;
			}
			object obj10 = obj9 + 16;
			obj10 = text;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD88C8]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [3CD88A8]
			object obj12 = 0;
			string text3 = session;
			// not recovered: Method not found @1EDE980
			object obj13 = default;
			bool flag3 = obj13 == null;
			object obj14 = 0;
			nint num = (nint)obj9;
			if (!flag3)
			{
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj16 = default;
				object obj15 = obj16 & 1;
				bool flag4 = obj15 == null;
				obj14 = 0;
				TaskAwaiter<System.__Canon> awaiter2 = default;
				taskAwaiter = awaiter2;
				if (!flag4)
				{
					goto IL_0211;
				}
				_003C_003E1__state = 1;
				object obj17 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
				obj17 = awaiter2;
				// not recovered: Method not found @1833880
				AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
				return;
			}
			goto IL_0337;
			IL_0345:
			NullReferenceException ex = new NullReferenceException();
			bool flag5 = num != 1;
			NullReferenceException ex2 = ex;
			if (!flag5)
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
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @18338E0
					// not recovered: Unmanaged memory load: [v403 @ X20_v7+v286 @ X22_v3*8]
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj27 = obj20;
				num = 61776440;
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				text3 = null;
				NullReferenceException ex3 = default;
				ex2 = ex3;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_0211:
			System.__Canon result2 = taskAwaiter.GetResult();
			if (result2 != null)
			{
				_003C_003E1__state = -2;
				AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder4 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				// not recovered: Unmanaged memory load: [v139 @ X0_v33 (System.__Canon)+18]
				((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder4)->SetResult((System.__Canon)0);
				return;
			}
			NullReferenceException ex4 = new NullReferenceException();
			text2 = null;
			goto IL_0321;
			IL_0337:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_0345;
			IL_0321:
			NullReferenceException ex6 = new NullReferenceException();
			num = (nint)text2;
			goto IL_0337;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60012D7")]
		[Address(RVA = "0x1A702C0", Offset = "0x1A6C2C0", Length = "0x68")]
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
	[Token(Token = "0x2000248")]
	private struct _003CWaitForEpic_003Ed__13 : IAsyncStateMachine
	{
		[Token(Token = "0x40017E8")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40017E9")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40017EA")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private int _003Ci_003E5__2;

		[Token(Token = "0x40017EB")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x60012D8")]
		[Address(RVA = "0x1A70328", Offset = "0x1A6C328", Length = "0x37C")]
		private unsafe void MoveNext()
		{
			object obj;
			if (_003C_003E1__state != 0)
			{
				_003Ci_003E5__2 = 0;
				obj = 0;
				goto IL_00b0;
			}
			_003C_003Eu__1 = (TaskAwaiter)0;
			_003C_003E1__state = -1;
			TaskAwaiter awaiter = _003C_003Eu__1;
			int num = -1;
			object obj2 = 0;
			obj = 0;
			goto IL_0478;
			IL_0478:
			awaiter.GetResult();
			bool flag = ++_003Ci_003E5__2 >= 100;
			nint num2 = unchecked((nint)null);
			object obj4;
			int num3;
			object obj6;
			object obj5 = default;
			if (!flag)
			{
				bool flag2 = obj2 == null;
				object obj3 = !flag2;
				obj4 = obj5;
				num2 = unchecked((nint)null);
				num3 = num;
				obj6 = obj;
				if (obj3 == null)
				{
					goto IL_00b0;
				}
				goto IL_0435;
			}
			// not recovered: Method not found @18338E0
			// not recovered: Method not found @18338E0
			object message = default;
			Debug.LogWarning(message);
			// not recovered: Method not found @18338E0
			string text = default;
			ApiException ex = new ApiException(0L, text);
			// not recovered: Method not found @18338E0
			// not recovered: Method not found @18338E0
			ArgumentNullException ex2 = new ArgumentNullException();
			object obj7 = default;
			if ((nint)obj7 == 1)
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
					AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Method not found @18338E0
					// not recovered: Unmanaged memory load: [v410 @ X20_v7+v273 @ X22_v3*8]
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj17 = obj10;
				object obj18 = 61775872 + 568;
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				string text2 = null;
				ArgumentNullException ex4 = default;
				ArgumentNullException ex3 = ex4;
			}
			else
			{
				string text2 = text;
				object obj18 = obj7;
				ArgumentNullException ex3 = ex2;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_0435:
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			if (instance != null)
			{
				// not recovered: Unmanaged memory load: [3CD8890]
				object obj19 = 0;
				object obj20 = obj19;
				// not recovered: Unmanaged memory load: [v229 @ X0_v12+98]
				object obj21 = 0;
				// not recovered: Unmanaged memory load: [v231 @ X8_v12+38]
				bool flag3 = (Handle)0 != null;
				bool flag4 = !flag3;
				object obj22 = !flag4;
				if (obj22 != null)
				{
					_003C_003E1__state = -2;
					AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->SetResult();
					return;
				}
				bool flag5 = obj6 == null;
				object obj23 = !flag5;
				if (obj23 == null)
				{
					obj6 = 1;
				}
				Task task = Task.Delay(100);
				bool flag6 = task == null;
				obj4 = 0;
				num2 = unchecked((nint)null);
				if (!flag6)
				{
					TaskAwaiter awaiter2 = task.GetAwaiter();
					bool isCompleted = awaiter.IsCompleted;
					bool flag7 = !isCompleted;
					object obj24 = !flag7;
					obj5 = 0;
					num = num3;
					obj = obj6;
					if (obj24 == null)
					{
						_003C_003E1__state = 0;
						object obj25 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
						obj25 = _003C_003Eu__1;
						// not recovered: Method not found @1833880
						AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0478;
				}
			}
			else
			{
				NullReferenceException ex5 = new NullReferenceException();
			}
			obj5 = obj4;
			throw new NullReferenceException();
			IL_00b0:
			obj4 = obj5;
			num2 = unchecked((nint)null);
			num3 = num;
			obj2 = 1;
			obj6 = obj;
			goto IL_0435;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60012D9")]
		[Address(RVA = "0x1A706A4", Offset = "0x1A6C6A4", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine _1)
		{
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetStateMachine(_1);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[Token(Token = "0x40017C6")]
	private const int RenewMinutes = 35;

	[Token(Token = "0x40017C7")]
	private static DateTime renewAt;

	[Token(Token = "0x17000273")]
	public static ProductUserId User
	{
		[CompilerGenerated]
		[Token(Token = "0x60012BC")]
		[Address(RVA = "0x1A6E354", Offset = "0x1A6A354", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD8748]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v38 @ X8_v4+8]
			return (ProductUserId)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x60012BD")]
		[Address(RVA = "0x1A6E39C", Offset = "0x1A6A39C", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD8748]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj4 = (nint)0 + (nint)8;
			// not recovered: Method not found @1833880
		}
	}

	[AsyncStateMachine(typeof(_003CUse_003Ed__7))]
	[Token(Token = "0x60012BE")]
	[Address(RVA = "0x1A6CCDC", Offset = "0x1A68CDC", Length = "0xF4")]
	public unsafe static Task<string> Use(string _1, string _2)
	{
		// not recovered: Method not found @22DEB64
		_003CUse_003Ed__7 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 40));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<string>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[AsyncStateMachine(typeof(_003CRenew_003Ed__8))]
	[Token(Token = "0x60012BF")]
	[Address(RVA = "0x1A6C76C", Offset = "0x1A6876C", Length = "0xC4")]
	public unsafe static Task Renew(string _1)
	{
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = AsyncTaskMethodBuilder.Create();
		_003CRenew_003Ed__8 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->Start(ref stateMachine);
		AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		return ((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->Task;
	}

	[AsyncStateMachine(typeof(_003CConnect_003Ed__9))]
	[Token(Token = "0x60012C0")]
	[Address(RVA = "0x1A6E3F4", Offset = "0x1A6A3F4", Length = "0xE0")]
	private unsafe static Task<ProductUserId> Connect(string _1)
	{
		// not recovered: Method not found @22DEB64
		_003CConnect_003Ed__9 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<ProductUserId>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[Token(Token = "0x60012C1")]
	[Address(RVA = "0x1A6E4D4", Offset = "0x1A6A4D4", Length = "0x160")]
	private static Task<LoginCallbackInfo> Enter(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD8760]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8768]
		object obj2 = 0;
		object obj3 = new object();
		TaskCompletionSource<LoginCallbackInfo> taskCompletionSource = new TaskCompletionSource<LoginCallbackInfo>();
		taskCompletionSource._002Ector();
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CD8780]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [3CD8788]
			object obj5 = 0;
			object obj6 = obj3 + 16;
			obj6 = taskCompletionSource;
			// not recovered: Method not found @1833880
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			EOSManager.OnConnectLoginCallback onloginCallback = new EOSManager.OnConnectLoginCallback(obj3, (IntPtr)obj5);
			if (instance != null)
			{
				instance.StartConnectLoginWithOptions(ExternalCredentialType.OpenidAccessToken, _1, null, onloginCallback);
				object obj7 = obj6;
				if (obj6 != null)
				{
					// not recovered: Unmanaged memory load: [v108 @ X8_v6+10]
					return (Task<LoginCallbackInfo>)0;
				}
			}
		}
		return (Task<LoginCallbackInfo>)(object)new NullReferenceException();
	}

	[AsyncStateMachine(typeof(_003CLink_003Ed__11))]
	[Token(Token = "0x60012C2")]
	[Address(RVA = "0x1A6E63C", Offset = "0x1A6A63C", Length = "0xD8")]
	private unsafe static Task<bool> Link(ContinuanceToken _1)
	{
		// not recovered: Method not found @22DEB64
		_003CLink_003Ed__11 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<bool>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<bool>)((nint)(&stateMachine) | (nint)8);
		return ((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder2)->Task;
	}

	[AsyncStateMachine(typeof(_003CCreate_003Ed__12))]
	[Token(Token = "0x60012C3")]
	[Address(RVA = "0x1A6E714", Offset = "0x1A6A714", Length = "0xD8")]
	private unsafe static Task<ProductUserId> Create(ContinuanceToken _1)
	{
		// not recovered: Method not found @22DEB64
		_003CCreate_003Ed__12 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<ProductUserId>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[AsyncStateMachine(typeof(_003CWaitForEpic_003Ed__13))]
	[Token(Token = "0x60012C4")]
	[Address(RVA = "0x1A6E7EC", Offset = "0x1A6A7EC", Length = "0xB0")]
	private unsafe static Task WaitForEpic()
	{
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = AsyncTaskMethodBuilder.Create();
		_003CWaitForEpic_003Ed__13 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->Start(ref stateMachine);
		AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		return ((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->Task;
	}

	[Token(Token = "0x60012C5")]
	[Address(RVA = "0x1A6E89C", Offset = "0x1A6A89C", Length = "0x110")]
	private unsafe static string CopyToken(ProductUserId _1)
	{
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		bool flag = instance == null;
		ProductUserId productUserId = _1;
		Result result;
		if (!flag)
		{
			ConnectInterface eOSConnectInterface = instance.GetEOSConnectInterface();
			bool flag2 = (object)eOSConnectInterface == null;
			productUserId = null;
			if (!flag2)
			{
				CopyIdTokenOptions options = default;
				result = eOSConnectInterface.CopyIdToken(ref options, out var outIdToken);
				bool flag3 = result == Result.Success;
				object obj = !flag3;
				object obj2 = 0;
				object obj3 = (object)(&outIdToken);
				productUserId = (ProductUserId)(&options);
				if (obj == null)
				{
					bool flag4 = (IdToken)outIdToken == (IdToken)(object)0;
					obj2 = 0;
					obj3 = (object)(&outIdToken);
					productUserId = (ProductUserId)(&options);
					if (!flag4)
					{
						IdToken value = outIdToken.Value;
						return (Utf8String)null;
					}
				}
				goto IL_0125;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		result = (Result)ex;
		goto IL_0125;
		IL_0125:
		ApiException ex2 = Fail(result);
		// not recovered: Method not found @18338E0
		return (string)(object)new ArgumentNullException();
	}

	[Token(Token = "0x60012C6")]
	[Address(RVA = "0x1A6E9AC", Offset = "0x1A6A9AC", Length = "0x114")]
	private unsafe static ApiException Fail(Result _1)
	{
		// not recovered: Unmanaged memory load: [3CD87B8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8718]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD87C0]
		object _2 = 0;
		object obj3 = default;
		string text = ((Enum)(&obj3)).ToString();
		string message = (string)obj + text;
		Debug.LogWarning(message);
		return new ApiException(0L, (string)_2);
	}
}
