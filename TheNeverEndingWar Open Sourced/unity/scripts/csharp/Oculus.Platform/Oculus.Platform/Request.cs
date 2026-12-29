using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2ILInjected;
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
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6000389")]
		[Address(RVA = "0x2118A30", Offset = "0x2114A30", Length = "0x4C")]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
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
			return false;
		}
	}

	[Token(Token = "0x6000381")]
	[Address(RVA = "0x22F66D8", Offset = "0x22F26D8", Length = "0xA0")]
	public Request(ulong requestID)
		: base(0uL)
	{
	}

	[Token(Token = "0x6000382")]
	[Address(RVA = "0x22F6778", Offset = "0x22F2778", Length = "0x1E4")]
	public Request<T> OnComplete(Message<T>.Callback callback)
	{
		return null;
	}

	[AsyncStateMachine(typeof(Request<>._003CGen_003Ed__9))]
	[Token(Token = "0x6000383")]
	[Address(RVA = "0x22F69D4", Offset = "0x22F29D4", Length = "0xB0")]
	public new Task<Message<T>> Gen()
	{
		return null;
	}

	[Token(Token = "0x6000384")]
	[Address(RVA = "0x22F6A84", Offset = "0x22F2A84", Length = "0x24")]
	public new TaskAwaiter<Message<T>> GetAwaiter()
	{
		return default;
	}

	[Token(Token = "0x6000385")]
	[Address(RVA = "0x22F6AA8", Offset = "0x22F2AA8", Length = "0x19C")]
	public override void HandleMessage(Message msg)
	{
	}

	[Token(Token = "0x6000386")]
	[Address(RVA = "0x22F695C", Offset = "0x22F295C", Length = "0x78")]
	private void Deliver(Message<T> typedMessage)
	{
	}

	[Token(Token = "0x6000387")]
	[Address(RVA = "0x22F8D80", Offset = "0x22F4D80", Length = "0x20")]
	private Message<T> TakePendingMessage()
	{
		return null;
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
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6000393")]
		[Address(RVA = "0x2F92784", Offset = "0x2F8E784", Length = "0x68")]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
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
	}

	[Token(Token = "0x600038D")]
	[Address(RVA = "0x2F91968", Offset = "0x2F8D968", Length = "0x7C")]
	public Request OnComplete(Message.Callback callback)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CGen_003Ed__8))]
	[Token(Token = "0x600038E")]
	[Address(RVA = "0x2F922F8", Offset = "0x2F8E2F8", Length = "0xD8")]
	public Task<Message> Gen()
	{
		return null;
	}

	[Token(Token = "0x600038F")]
	[Address(RVA = "0x2F923D0", Offset = "0x2F8E3D0", Length = "0x1C")]
	public TaskAwaiter<Message> GetAwaiter()
	{
		return default;
	}

	[Token(Token = "0x6000390")]
	[Address(RVA = "0x2F923EC", Offset = "0x2F8E3EC", Length = "0x74")]
	public virtual void HandleMessage(Message msg)
	{
	}

	[Token(Token = "0x6000391")]
	[Address(RVA = "0x2F92460", Offset = "0x2F8E460", Length = "0x50")]
	public static void RunCallbacks(uint limit = 0u)
	{
	}
}
