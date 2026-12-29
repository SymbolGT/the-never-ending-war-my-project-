using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Deloadify;

[Token(Token = "0x2000232")]
internal static class Accounts
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000233")]
	private struct _003CRenew_003Ed__1 : IAsyncStateMachine
	{
		[Token(Token = "0x40017A0")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40017A1")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40017A2")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public Session session;

		[Token(Token = "0x40017A3")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x60012A5")]
		[Address(RVA = "0x1A6C3E8", Offset = "0x1A683E8", Length = "0x384")]
		private unsafe void MoveNext()
		{
			TaskAwaiter awaiter = default;
			nint num = default;
			if (_003C_003E1__state != 0)
			{
				if (_003C_003E1__state == 1)
				{
					_003C_003Eu__1 = (TaskAwaiter)0;
					_003C_003E1__state = -1;
					awaiter = _003C_003Eu__1;
					goto IL_02aa;
				}
				Session session = this.session;
				if (this.session == null)
				{
					goto IL_033b;
				}
				// not recovered: Unmanaged memory load: [3CD8650]
				object obj = 0;
				bool flag = session.backend == (string)obj;
				bool flag2 = !flag;
				object obj2 = 0;
				num = (nint)obj;
				if (flag2)
				{
					goto IL_024c;
				}
				Session session2 = this.session;
				bool flag3 = this.session == null;
				obj2 = 0;
				num = (nint)obj;
				if (flag3)
				{
					goto IL_0349;
				}
				Account epic = session2.epic;
				bool flag4 = session2.epic == null;
				obj2 = 0;
				num = (nint)obj;
				if (flag4)
				{
					goto IL_0357;
				}
				Task task = EpicLogin.Renew(epic.token);
				bool flag5 = task == null;
				obj2 = 0;
				num = (nint)obj;
				if (flag5)
				{
					goto IL_0365;
				}
				TaskAwaiter awaiter2 = task.GetAwaiter();
				bool isCompleted = awaiter.IsCompleted;
				bool flag6 = !isCompleted;
				object obj3 = !flag6;
				obj2 = 0;
				if (obj3 == null)
				{
					_003C_003E1__state = 0;
					object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
					obj4 = awaiter;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter)0;
				_003C_003E1__state = -1;
				awaiter = _003C_003Eu__1;
			}
			awaiter.GetResult();
			num = unchecked((nint)null);
			goto IL_024c;
			IL_0365:
			NullReferenceException ex = new NullReferenceException();
			bool flag7 = num != 1;
			NullReferenceException ex2 = ex;
			if (!flag7)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj5 = 0;
				object obj7 = default;
				object obj6 = obj7;
				// not recovered: Method not found @1834088
				object obj9 = default;
				object obj8 = obj9 & 1;
				if (obj8 != null)
				{
					object obj10 = 0;
					object obj12 = default;
					object obj11 = (object)(&obj12);
					object obj13 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Method not found @18338E0
					// not recovered: Unmanaged memory load: [v414 @ X20_v8+v271 @ X22_v2*8]
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj14 = obj7;
				num = 61776440;
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				object obj2 = 0;
				NullReferenceException ex3 = default;
				ex2 = ex3;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_02aa:
			awaiter.GetResult();
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->SetResult();
			return;
			IL_024c:
			// not recovered: Unmanaged memory load: [3CD7CF0]
			object obj15 = 0;
			object obj16 = obj15;
			// not recovered: Unmanaged memory load: [v332 @ X0_v43+98]
			object obj17 = 0;
			// not recovered: Unmanaged memory load: [v140 @ X8_v27+30]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v140 @ X8_v27+30]
				TaskAwaiter awaiter3 = ((Task)0).GetAwaiter();
				if (awaiter.IsCompleted)
				{
					goto IL_02aa;
				}
				_003C_003E1__state = 1;
				object obj18 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
				obj18 = awaiter;
				// not recovered: Method not found @1833880
				AsyncTaskMethodBuilder asyncTaskMethodBuilder4 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder4)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
				return;
			}
			NullReferenceException ex4 = new NullReferenceException();
			goto IL_033b;
			IL_033b:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_0349;
			IL_0349:
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_0357;
			IL_0357:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_0365;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60012A6")]
		[Address(RVA = "0x1A6C830", Offset = "0x1A68830", Length = "0x68")]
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
	[Token(Token = "0x2000234")]
	private struct _003CUse_003Ed__0 : IAsyncStateMachine
	{
		[Token(Token = "0x40017A4")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40017A5")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		[Token(Token = "0x40017A6")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public Session session;

		[Token(Token = "0x40017A7")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter<string> _003C_003Eu__1;

		[Token(Token = "0x40017A8")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter _003C_003Eu__2;

		[Token(Token = "0x60012A7")]
		[Address(RVA = "0x1A6C898", Offset = "0x1A68898", Length = "0x444")]
		private unsafe void MoveNext()
		{
			TaskAwaiter<System.__Canon> taskAwaiter;
			if (_003C_003E1__state != 0)
			{
				TaskAwaiter awaiter3 = default;
				Session session;
				nint num;
				if (_003C_003E1__state != 1)
				{
					session = this.session;
					if (this.session == null)
					{
						goto IL_032e;
					}
					// not recovered: Unmanaged memory load: [3CD8650]
					object obj = 0;
					object obj2;
					if (session.backend == (string)obj)
					{
						session = this.session;
						bool flag = this.session == null;
						obj2 = 0;
						num = (nint)obj;
						if (flag)
						{
							goto IL_033c;
						}
						Account epic = session.epic;
						bool flag2 = session.epic == null;
						obj2 = 0;
						num = (nint)obj;
						if (flag2)
						{
							goto IL_034a;
						}
						Task<string> task = EpicLogin.Use(epic.token, session.token);
						bool flag3 = task == null;
						obj2 = 0;
						num = (nint)session.token;
						if (flag3)
						{
							goto IL_0366;
						}
						// not recovered: Method not found @23A211C
						// not recovered: Method not found @2380FC0
						object obj4 = default;
						object obj3 = obj4 & 1;
						bool flag4 = obj3 == null;
						object obj5 = !flag4;
						TaskAwaiter<System.__Canon> awaiter = default;
						taskAwaiter = awaiter;
						if (obj5 == null)
						{
							_003C_003E1__state = 0;
							object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
							obj6 = awaiter;
							// not recovered: Method not found @1833880
							AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_054d;
					}
					// not recovered: Unmanaged memory load: [3CD7CF0]
					object obj7 = 0;
					object obj8 = obj7;
					// not recovered: Unmanaged memory load: [v350 @ X0_v69+98]
					session = (Session)0;
					bool flag5 = session.playerId == null;
					obj2 = 0;
					num = (nint)obj;
					if (flag5)
					{
						goto IL_0358;
					}
					TaskAwaiter awaiter2 = ((Task)(object)session.playerId).GetAwaiter();
					bool isCompleted = awaiter3.IsCompleted;
					bool flag6 = !isCompleted;
					object obj9 = !flag6;
					obj2 = 0;
					if (obj9 == null)
					{
						_003C_003E1__state = 1;
						object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
						obj10 = awaiter3;
						// not recovered: Method not found @1833880
						AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
						return;
					}
				}
				else
				{
					_003C_003Eu__2 = (TaskAwaiter)0;
					_003C_003E1__state = -1;
					awaiter3 = _003C_003Eu__2;
				}
				awaiter3.GetResult();
				session = this.session;
				bool flag7 = this.session == null;
				object obj11 = !flag7;
				num = unchecked((nint)null);
				if (obj11 == null)
				{
					NullReferenceException ex = new NullReferenceException();
					num = unchecked((nint)null);
					goto IL_032e;
				}
				// not recovered: Method not found @18338E0
				// not recovered: Method not found @18338E0
				string text = default;
				string text2 = default;
				string message = text + session.backend + text2;
				// not recovered: Method not found @18338E0
				InvalidOperationException ex2 = new InvalidOperationException(message);
				// not recovered: Method not found @18338E0
				ArgumentNullException ex3 = new ArgumentNullException();
				object obj12 = default;
				bool flag8 = (nint)obj12 != 1;
				object obj13 = 0;
				object obj14 = obj12;
				ArgumentNullException ex4 = ex3;
				if (!flag8)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Unmanaged memory load: [3CD4FE8]
					object obj15 = 0;
					object obj17 = default;
					object obj16 = obj17;
					// not recovered: Method not found @1834088
					object obj19 = default;
					object obj18 = obj19 & 1;
					if (obj18 != null)
					{
						object obj20 = 0;
						object obj22 = default;
						object obj21 = (object)(&obj22);
						object obj23 = 0;
						// not recovered: Method not found @3AE3D80
						_003C_003E1__state = -2;
						AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						// not recovered: Method not found @18338E0
						// not recovered: Method not found @18338E0
						// not recovered: Unmanaged memory load: [v426 @ X20_v13+v241 @ X22_v5*8]
						((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->SetException((Exception)0);
						return;
					}
					// not recovered: Method not found @3AE3E10
					object obj24 = obj17;
					obj14 = 61775872 + 568;
					// not recovered: Method not found @3AE3E20
					// not recovered: Method not found @3AE3D80
					obj13 = 0;
					ArgumentNullException ex5 = default;
					ex4 = ex5;
				}
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			_003C_003Eu__1 = (TaskAwaiter<string>)0;
			_003C_003E1__state = -1;
			taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			goto IL_054d;
			IL_034a:
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_0358;
			IL_032e:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_033c;
			IL_033c:
			NullReferenceException ex8 = new NullReferenceException();
			goto IL_034a;
			IL_054d:
			System.__Canon result = taskAwaiter.GetResult();
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder4 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder4)->SetResult(result);
			return;
			IL_0366:
			throw new NullReferenceException();
			IL_0358:
			NullReferenceException ex9 = new NullReferenceException();
			goto IL_0366;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60012A8")]
		[Address(RVA = "0x1A6CDD0", Offset = "0x1A68DD0", Length = "0x68")]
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

	[AsyncStateMachine(typeof(_003CUse_003Ed__0))]
	[Token(Token = "0x60012A2")]
	[Address(RVA = "0x1A6C244", Offset = "0x1A68244", Length = "0xDC")]
	public unsafe static Task<string> Use(Session _1)
	{
		// not recovered: Method not found @22DEB64
		_003CUse_003Ed__0 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<string>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[AsyncStateMachine(typeof(_003CRenew_003Ed__1))]
	[Token(Token = "0x60012A3")]
	[Address(RVA = "0x1A6C320", Offset = "0x1A68320", Length = "0xC4")]
	public unsafe static Task Renew(Session _1)
	{
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = AsyncTaskMethodBuilder.Create();
		_003CRenew_003Ed__1 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->Start(ref stateMachine);
		AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		return ((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->Task;
	}

	[Token(Token = "0x60012A4")]
	[Address(RVA = "0x1A6C3E4", Offset = "0x1A683E4", Length = "0x4")]
	public static void Forget()
	{
	}
}
