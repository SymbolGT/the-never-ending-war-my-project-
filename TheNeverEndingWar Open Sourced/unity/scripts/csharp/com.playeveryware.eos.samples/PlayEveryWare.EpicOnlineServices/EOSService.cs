using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Cpp2ILInjected;
using Epic.OnlineServices;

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
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x21170D4", Offset = "0x21130D4", Length = "0x4C")]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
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
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x1BEE074", Offset = "0x1BEA074", Length = "0x68")]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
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
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600001F")]
		[Address(RVA = "0x1BEE6C8", Offset = "0x1BEA6C8", Length = "0x68")]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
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

	[Token(Token = "0x4000003")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x19")]
	private bool _disposed;

	[Token(Token = "0x17000001")]
	[field: Token(Token = "0x4000002")]
	[field: Cpp2ILInjected.FieldOffset(Offset = "0x18")]
	protected bool RequiresAuthentication
	{
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x1BED4E0", Offset = "0x1BE94E0", Length = "0x8")]
		get;
	}

	[Token(Token = "0x14000001")]
	public event ServiceUpdatedEventHandler Updated
	{
		[CompilerGenerated]
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x1BED380", Offset = "0x1BE9380", Length = "0xB0")]
		add
		{
		}
		[CompilerGenerated]
		[Token(Token = "0x6000002")]
		[Address(RVA = "0x1BED430", Offset = "0x1BE9430", Length = "0xB0")]
		remove
		{
		}
	}

	[Token(Token = "0x6000004")]
	[Address(RVA = "0x1BED4E8", Offset = "0x1BE94E8", Length = "0xE0")]
	protected EOSService(bool requiresAuthentication = true)
	{
	}

	[Token(Token = "0x6000005")]
	[Address(RVA = "0x1BED68C", Offset = "0x1BE968C", Length = "0x6C")]
	public void Dispose()
	{
	}

	[Token(Token = "0x6000006")]
	[Address(RVA = "0x1BED6F8", Offset = "0x1BE96F8", Length = "0xE4")]
	protected virtual void Dispose(bool disposing)
	{
	}

	[Token(Token = "0x6000007")]
	[Address(RVA = "0x1BED7DC", Offset = "0x1BE97DC", Length = "0xC")]
	protected virtual void Reset()
	{
	}

	[Token(Token = "0x6000008")]
	[Address(RVA = "0x1BED7E8", Offset = "0x1BE97E8", Length = "0xB8")]
	~EOSService()
	{
	}

	[Token(Token = "0x6000009")]
	[Address(RVA = "0x1BED8A0", Offset = "0x1BE98A0", Length = "0x128")]
	protected bool TryGetProductUserId(out ProductUserId productUserId)
	{
		productUserId = null;
		return false;
	}

	[Token(Token = "0x600000A")]
	[Address(RVA = "0x1BED9C8", Offset = "0x1BE99C8", Length = "0x20")]
	private void OnAuthenticationChanged(bool authenticated, AuthenticationListener.LoginChangeKind changeType)
	{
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
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__17))]
	[Token(Token = "0x600000D")]
	[Address(RVA = "0x1BED5C8", Offset = "0x1BE95C8", Length = "0xC4")]
	public Task RefreshAsync()
	{
		return null;
	}

	[Token(Token = "0x600000E")]
	protected abstract Task InternalRefreshAsync();

	[Token(Token = "0x600000F")]
	[Address(RVA = "0x1BED9F8", Offset = "0x1BE99F8", Length = "0x1C")]
	protected void NotifyUpdated()
	{
	}

	[Token(Token = "0x6000010")]
	[Address(RVA = "0x1BEDA14", Offset = "0x1BE9A14", Length = "0x30")]
	protected static bool ShouldRetryAfterReconnect(Result resultCode)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CExecuteWithAuthRetryAsync_003Ed__21<>))]
	[Token(Token = "0x6000011")]
	[Address(RVA = "0x1E655DC", Offset = "0x1E615DC", Length = "0xDC")]
	protected Task<(Result, T)> ExecuteWithAuthRetryAsync<T>(Func<ProductUserId, Task<(Result ResultCode, T Value)>> operation)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CWhenAuthenticatedAsync_003Ed__22))]
	[Token(Token = "0x6000012")]
	[Address(RVA = "0x1BEDA44", Offset = "0x1BE9A44", Length = "0xBC")]
	protected Task WhenAuthenticatedAsync(int timeoutMs = 30000)
	{
		return null;
	}
}
