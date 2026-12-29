using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x20000F1")]
public class Request<T> : Request
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x20000F2")]
	private struct _003CGen_003Ed__9 : IAsyncStateMachine
	{
		[Token(Token = "0x40002CA")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40002CB")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public AsyncTaskMethodBuilder<Message<T>> _003C_003Et__builder;

		[Token(Token = "0x40002CC")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public Request<T> _003C_003E4__this;

		[Token(Token = "0x40002CD")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		private TaskAwaiter<Message<T>> _003C_003Eu__1;

		[Token(Token = "0x6000388")]
		[Address(RVA = "0x2118594", Offset = "0x2114594", Length = "0x49C")]
		private unsafe void MoveNext()
		{
			object obj9 = default;
			nint num2 = default;
			if (_003C_003E1__state != 0)
			{
				// not recovered: Unmanaged memory load: [this @ X0 (Oculus.Platform.Request`1<T>+<Gen>d__9<T>)+20]
				Request request = (Request)0;
				// not recovered: Unmanaged memory load: [this @ X0 (Oculus.Platform.Request`1<T>+<Gen>d__9<T>)+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v52 @ X21_v6 (Oculus.Platform.Request)+48]
					bool lockTaken = default;
					Monitor.Enter(0, ref lockTaken);
					// not recovered: Unmanaged memory load: [v52 @ X21_v6 (Oculus.Platform.Request)+30]
					bool flag = (nint)0 == 0;
					object obj = !flag;
					string text;
					if (obj == null)
					{
						// not recovered: Unmanaged memory load: [this @ X0 (Oculus.Platform.Request`1<T>+<Gen>d__9<T>)+20]
						object obj2 = (nint)0 + (nint)56;
						bool flag2 = obj2 == null;
						object obj3 = !flag2;
						if (obj3 == null)
						{
							ArgumentNullException ex = (ArgumentNullException)0;
							TaskCompletionSource<System.__Canon> taskCompletionSource = new TaskCompletionSource<System.__Canon>();
							obj2 = taskCompletionSource;
							// not recovered: Method not found @1833880
							// not recovered: Method not found @22F8D80
							int num = default;
							object obj4 = (object)(&num);
							object obj5 = obj4 & 0x80000000L;
							bool flag3 = obj5 == null;
							num2 = unchecked((nint)null);
							if (!flag3)
							{
								object obj6 = (object)(&lockTaken);
								bool flag4 = obj6 == null;
								num2 = unchecked((nint)null);
								if (!flag4)
								{
									object obj8 = default;
									object obj7 = (object)(&obj8);
									Monitor.Exit(obj7);
									num2 = unchecked((nint)null);
								}
							}
							obj9 = 1;
							text = null;
							goto IL_03c7;
						}
					}
					// not recovered: Method not found @18338E0
					string message = default;
					UnityException ex2 = new UnityException(message);
					// not recovered: Method not found @18338E0
					ArgumentNullException ex3 = new ArgumentNullException();
					text = null;
				}
				NullReferenceException ex4 = new NullReferenceException();
				goto IL_03c7;
			}
			_ = 0;
			_003C_003E1__state = -1;
			// not recovered: Unmanaged memory load: [this @ X0 (Oculus.Platform.Request`1<T>+<Gen>d__9<T>)+28]
			TaskAwaiter<System.__Canon> taskAwaiter = (TaskAwaiter<System.__Canon>)0;
			obj9 = 0;
			System.__Canon result = taskAwaiter.GetResult();
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			bool flag5 = obj9 == null;
			object obj10 = !flag5;
			if (obj10 == null)
			{
			}
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->SetResult(result);
			return;
			IL_03c7:
			OutOfMemoryException ex5 = new OutOfMemoryException();
			// not recovered: Method not found @186C100
			NullReferenceException ex6 = new NullReferenceException();
			NullReferenceException ex7 = new NullReferenceException();
			bool flag6 = num2 != 1;
			NullReferenceException ex8 = ex7;
			if (!flag6)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj11 = 0;
				object obj13 = default;
				object obj12 = obj13;
				// not recovered: Method not found @1834088
				object obj15 = default;
				object obj14 = obj15 & 1;
				if (obj14 != null)
				{
					object obj16 = 0;
					object obj18 = default;
					object obj17 = (object)(&obj18);
					object obj19 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					bool flag7 = obj9 == null;
					object obj20 = !flag7;
					if (obj20 == null)
					{
					}
					// not recovered: Unmanaged memory load: [v458 @ X21_v9+v326 @ X23_v6*8]
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj21 = obj13;
				num2 = 61776440;
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				NullReferenceException ex9 = default;
				ex8 = ex9;
				string text = null;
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
		[Token(Token = "0x6000389")]
		[Address(RVA = "0x2118A30", Offset = "0x2114A30", Length = "0x4C")]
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

	[Token(Token = "0x40002C5")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	public readonly Type requestType;

	[Token(Token = "0x40002C6")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private Message<T>.Callback _genericCallback;

	[Token(Token = "0x40002C7")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private TaskCompletionSource<Message<T>> _tcs;

	[Token(Token = "0x40002C8")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private Message<T> _pendingMessage;

	[Token(Token = "0x40002C9")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private readonly object _handlerLock;

	[Token(Token = "0x17000023")]
	public bool HasCallback
	{
		[Token(Token = "0x6000380")]
		[Address(RVA = "0x22F8760", Offset = "0x22F4760", Length = "0x28")]
		get
		{
			bool flag = _callback == null;
			object obj = !flag;
			if (obj != null || _genericCallback != null)
			{
				return true;
			}
			bool flag2 = _tcs == null;
			return !flag2;
		}
	}

	[Token(Token = "0x6000381")]
	[Address(RVA = "0x22F66D8", Offset = "0x22F26D8", Length = "0xA0")]
	public Request(ulong requestID)
	{
		// not recovered: Unmanaged memory load: [3CDA8B8]
		object obj = 0;
		object obj2 = new object();
		object obj3 = this + 72;
		obj3 = obj2;
		// not recovered: Method not found @1833880
		base._002Ector(requestID);
		nint num = 0;
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)num);
		object obj4 = this + 40;
		obj4 = typeFromHandle;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000382")]
	[Address(RVA = "0x22F6778", Offset = "0x22F2778", Length = "0x1E4")]
	public unsafe Request<T> OnComplete(Message<T>.Callback callback)
	{
		bool lockTaken = default;
		Monitor.Enter(_handlerLock, ref lockTaken);
		object obj = this + 48;
		bool flag = obj == null;
		object obj2 = !flag;
		object obj5;
		OutOfMemoryException ex;
		object obj6;
		nint num;
		object obj8;
		object obj7;
		if (obj2 == null)
		{
			bool flag2 = _tcs == null;
			object obj3 = !flag2;
			if (obj3 == null)
			{
				obj = callback;
				// not recovered: Method not found @1833880
				object obj4 = this + 64;
				obj5 = obj4;
				obj4 = 0;
				// not recovered: Method not found @1833880
				ex = null;
				obj6 = 0;
				obj7 = 0;
				num = unchecked((nint)null);
				obj8 = 6;
				goto IL_030c;
			}
		}
		// not recovered: Method not found @18338E0
		string message = default;
		UnityException ex2 = new UnityException(message);
		// not recovered: Method not found @18338E0
		ArgumentNullException ex3 = new ArgumentNullException();
		ex = null;
		obj6 = 0;
		obj7 = 0;
		IntPtr intPtr = default;
		num = intPtr;
		goto IL_01e6;
		IL_01f4:
		// not recovered: Method not found @186C100
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj6 = 1;
		}
		else
		{
			if (num != 1)
			{
				// not recovered: Method not found @15D5390
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				Request<T> result = default;
				return result;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj9 = default;
			ex = (OutOfMemoryException)obj9;
		}
		obj5 = 0;
		obj8 = 0;
		goto IL_030c;
		IL_018b:
		return this;
		IL_01e6:
		OutOfMemoryException ex4 = new OutOfMemoryException();
		goto IL_01f4;
		IL_030c:
		object obj10 = (object)(&lockTaken);
		if (obj10 != null)
		{
			object obj12 = default;
			object obj11 = (object)(&obj12);
			Monitor.Exit(obj11);
			num = unchecked((nint)null);
		}
		bool flag3 = ex == null;
		object obj13 = !flag3;
		if (obj13 != null)
		{
			goto IL_01e6;
		}
		bool flag4 = obj6 == null;
		object obj14 = !flag4;
		ex4 = ex;
		if (obj14 == null)
		{
			if ((nint)obj8 != 6)
			{
				bool flag5 = obj8 == null;
				object obj15 = !flag5;
				if (obj15 != null)
				{
					goto IL_018b;
				}
			}
			Callback.AddRequest(this);
			if (obj5 != null)
			{
				nint num2 = 0;
				// not recovered: Method not found @22F695C
			}
			goto IL_018b;
		}
		goto IL_01f4;
	}

	[AsyncStateMachine(typeof(Request<>._003CGen_003Ed__9))]
	[Token(Token = "0x6000383")]
	[Address(RVA = "0x22F69D4", Offset = "0x22F29D4", Length = "0xB0")]
	public new unsafe Task<Message<T>> Gen()
	{
		// not recovered: Method not found @22DEB64
		Request<bool>._003CGen_003Ed__9 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<Message<T>>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[Token(Token = "0x6000384")]
	[Address(RVA = "0x22F6A84", Offset = "0x22F2A84", Length = "0x24")]
	public new TaskAwaiter<Message<T>> GetAwaiter()
	{
		nint num = 0;
		// not recovered: Method not found @22F69D4
		object obj = default;
		if (obj != null)
		{
			// not recovered: Method not found @23A211C
			TaskAwaiter<Message<T>> result = default;
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (TaskAwaiter<Message<T>>)ex;
	}

	[Token(Token = "0x6000385")]
	[Address(RVA = "0x22F6AA8", Offset = "0x22F2AA8", Length = "0x19C")]
	public unsafe override void HandleMessage(Message msg)
	{
		Message message = default;
		object obj4 = default;
		OutOfMemoryException ex = default;
		object obj5 = default;
		object obj6 = default;
		nint num3;
		object obj7;
		if (message != null)
		{
			nint num = 0;
			Message message2 = null;
			nint num2 = 0;
			// not recovered: Method not found @216EC20
			bool lockTaken = default;
			Monitor.Enter(_handlerLock, ref lockTaken);
			bool flag = _callback == null;
			object obj = !flag;
			object handlerLock = default;
			Message message3;
			HorizonStatus status;
			string data;
			int cookie;
			Request<T> request;
			if (obj == null)
			{
				bool flag2 = _genericCallback == null;
				object obj2 = !flag2;
				if (obj2 == null && _tcs == null)
				{
					object obj3 = this + 64;
					obj3 = message2;
					// not recovered: Method not found @1833880
					obj4 = 0;
					ex = null;
					obj5 = (object)(&handlerLock);
					obj6 = (object)(&lockTaken);
					handlerLock = _handlerLock;
					lockTaken = false;
					message3 = message2;
					status = message.status;
					data = message.data;
					cookie = message.cookie;
					num3 = unchecked((nint)null);
					message = message2;
					obj7 = 3;
					request = this;
					goto IL_0367;
				}
			}
			obj4 = 0;
			ex = null;
			obj5 = (object)(&handlerLock);
			obj6 = (object)(&lockTaken);
			handlerLock = _handlerLock;
			lockTaken = false;
			message3 = message2;
			status = message.status;
			data = message.data;
			cookie = message.cookie;
			num3 = unchecked((nint)null);
			message = (Message)(&lockTaken);
			obj7 = 4;
			request = this;
			goto IL_0367;
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_02ab;
		IL_02b9:
		// not recovered: Method not found @186C100
		if ((nint)message == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj4 = 1;
		}
		else
		{
			if ((nint)message != 1)
			{
				// not recovered: Method not found @15D5390
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj8 = default;
			ex = (OutOfMemoryException)obj8;
		}
		IntPtr intPtr = default;
		num3 = intPtr;
		obj7 = 0;
		goto IL_0367;
		IL_02ab:
		OutOfMemoryException ex3 = new OutOfMemoryException();
		goto IL_02b9;
		IL_0367:
		if (obj6 != null)
		{
			Monitor.Exit(obj5);
			message = null;
		}
		bool flag3 = ex == null;
		object obj9 = !flag3;
		intPtr = num3;
		if (obj9 != null)
		{
			goto IL_02ab;
		}
		bool flag4 = obj4 == null;
		object obj10 = !flag4;
		intPtr = num3;
		ex3 = ex;
		if (obj10 == null)
		{
			object obj11 = obj7 | 4;
			if ((nint)obj11 == 4)
			{
				nint num4 = 0;
				// not recovered: Method not found @22F695C
			}
			return;
		}
		goto IL_02b9;
	}

	[Token(Token = "0x6000386")]
	[Address(RVA = "0x22F695C", Offset = "0x22F295C", Length = "0x78")]
	private void Deliver(Message<T> typedMessage)
	{
		bool flag = _callback == null;
		object obj = !flag;
		Message<T>.Callback callback = (Message<T>.Callback)(object)_callback;
		if (obj == null)
		{
			callback = _genericCallback;
			if (_genericCallback == null)
			{
				goto IL_008e;
			}
		}
		IntPtr method_code = ((Delegate)callback).method_code;
		IntPtr method = ((Delegate)callback).method;
		IntPtr invoke_impl = ((Delegate)callback).invoke_impl;
		// not recovered: Indirect jump: v10 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
		goto IL_008e;
		IL_008e:
		if (_tcs != null)
		{
			((TaskCompletionSource<System.__Canon>)(object)_tcs).SetResult((System.__Canon)(object)typedMessage);
			return;
		}
		// not recovered: Method not found @18338E0
		string message = default;
		UnityException ex = new UnityException(message);
		// not recovered: Method not found @18338E0
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6000387")]
	[Address(RVA = "0x22F8D80", Offset = "0x22F4D80", Length = "0x20")]
	private Message<T> TakePendingMessage()
	{
		object obj = this + 64;
		obj = 0;
		// not recovered: Method not found @1833880
		return (Message<T>)obj;
	}
}
[Preserve]
[Token(Token = "0x20000F3")]
public class Request
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x20000F4")]
	private struct _003CGen_003Ed__8 : IAsyncStateMachine
	{
		[Token(Token = "0x40002D1")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40002D2")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<Message> _003C_003Et__builder;

		[Token(Token = "0x40002D3")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public Request _003C_003E4__this;

		[Token(Token = "0x40002D4")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter<Message> _003C_003Eu__1;

		[Token(Token = "0x6000392")]
		[Address(RVA = "0x2F924B0", Offset = "0x2F8E4B0", Length = "0x2D4")]
		private unsafe void MoveNext()
		{
			TaskAwaiter<System.__Canon> taskAwaiter;
			object obj3;
			if (_003C_003E1__state != 0)
			{
				// not recovered: Unmanaged memory load: [3CEED50]
				object obj = 0;
				TaskCompletionSource<System.__Canon> taskCompletionSource = new TaskCompletionSource<System.__Canon>();
				// not recovered: Unmanaged memory load: [3D027F0]
				object obj2 = 0;
				obj3 = obj2;
				if (_003C_003E4__this != null)
				{
					object obj4 = _003C_003E4__this + 32;
					obj4 = taskCompletionSource;
					// not recovered: Method not found @1833880
					Callback.AddRequest(_003C_003E4__this);
					object obj5 = obj4;
					bool flag = obj4 == null;
					obj3 = 0;
					if (!flag)
					{
						// not recovered: Unmanaged memory load: [v79 @ X8_v27+10]
						bool flag2 = (nint)0 == 0;
						obj3 = 0;
						if (flag2)
						{
							goto IL_01e4;
						}
						// not recovered: Method not found @23A211C
						// not recovered: Method not found @2380FC0
						object obj7 = default;
						object obj6 = obj7 & 1;
						bool flag3 = obj6 == null;
						object obj8 = !flag3;
						TaskAwaiter<System.__Canon> awaiter = default;
						taskAwaiter = awaiter;
						if (obj8 == null)
						{
							_003C_003E1__state = 0;
							object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
							obj9 = awaiter;
							// not recovered: Method not found @1833880
							AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0353;
					}
				}
				else
				{
					NullReferenceException ex = new NullReferenceException();
				}
				NullReferenceException ex2 = new NullReferenceException();
				goto IL_01e4;
			}
			_003C_003Eu__1 = (TaskAwaiter<Message>)0;
			_003C_003E1__state = -1;
			taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			goto IL_0353;
			IL_0353:
			System.__Canon result = taskAwaiter.GetResult();
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->SetResult(result);
			return;
			IL_01e4:
			NullReferenceException ex3 = new NullReferenceException();
			bool flag4 = (nint)obj3 != 1;
			NullReferenceException ex4 = ex3;
			if (!flag4)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj10 = 0;
				object obj12 = default;
				object obj11 = obj12;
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
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @18338E0
					// not recovered: Unmanaged memory load: [v268 @ X20_v11+v171 @ X22_v5*8]
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj19 = obj12;
				obj3 = 61775872 + 568;
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				NullReferenceException ex5 = default;
				ex4 = ex5;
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
		[Token(Token = "0x6000393")]
		[Address(RVA = "0x2F92784", Offset = "0x2F8E784", Length = "0x68")]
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

	[Token(Token = "0x40002CF")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
	protected Message.Callback _callback;

	[Token(Token = "0x40002D0")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
	private TaskCompletionSource<Message> _tcs;

	[Token(Token = "0x17000024")]
	[field: Token(Token = "0x40002CE")]
	[field: Cpp2ILInjected.FieldOffset(Offset = "0x10")]
	public ulong RequestID
	{
		[Token(Token = "0x600038A")]
		[Address(RVA = "0x2F922E8", Offset = "0x2F8E2E8", Length = "0x8")]
		get;
		[Token(Token = "0x600038B")]
		[Address(RVA = "0x2F922F0", Offset = "0x2F8E2F0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600038C")]
	[Address(RVA = "0x2F88178", Offset = "0x2F84178", Length = "0x28")]
	public Request(ulong requestID)
	{
		RequestID = requestID;
	}

	[Token(Token = "0x600038D")]
	[Address(RVA = "0x2F91968", Offset = "0x2F8D968", Length = "0x7C")]
	public Request OnComplete(Message.Callback callback)
	{
		object obj = this + 24;
		obj = callback;
		// not recovered: Method not found @1833880
		Callback.AddRequest(this);
		return this;
	}

	[AsyncStateMachine(typeof(_003CGen_003Ed__8))]
	[Token(Token = "0x600038E")]
	[Address(RVA = "0x2F922F8", Offset = "0x2F8E2F8", Length = "0xD8")]
	public unsafe Task<Message> Gen()
	{
		// not recovered: Method not found @22DEB64
		_003CGen_003Ed__8 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<Message>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[Token(Token = "0x600038F")]
	[Address(RVA = "0x2F923D0", Offset = "0x2F8E3D0", Length = "0x1C")]
	public TaskAwaiter<Message> GetAwaiter()
	{
		Task<Message> task = Gen();
		if (task != null)
		{
			// not recovered: Method not found @23A211C
			TaskAwaiter<Message> result = default;
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (TaskAwaiter<Message>)ex;
	}

	[Token(Token = "0x6000390")]
	[Address(RVA = "0x2F923EC", Offset = "0x2F8E3EC", Length = "0x74")]
	public virtual void HandleMessage(Message msg)
	{
		Message.Callback callback = _callback;
		if (_callback != null)
		{
			IntPtr method_code = ((Delegate)callback).method_code;
			IntPtr method = ((Delegate)callback).method;
			IntPtr invoke_impl = ((Delegate)callback).invoke_impl;
			// not recovered: Indirect jump: v5 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
		}
		if (_tcs != null)
		{
			((TaskCompletionSource<System.__Canon>)(object)_tcs).SetResult((System.__Canon)(object)msg);
			return;
		}
		// not recovered: Method not found @18338E0
		string message = default;
		UnityException ex = new UnityException(message);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6000391")]
	[Address(RVA = "0x2F92460", Offset = "0x2F8E460", Length = "0x50")]
	public static void RunCallbacks(uint limit = 0u)
	{
		Callback.RunCallbacks();
	}
}
