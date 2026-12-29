using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.Connect;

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
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60012CF")]
		[Address(RVA = "0x1A6F250", Offset = "0x1A6B250", Length = "0x68")]
		private void SetStateMachine(IAsyncStateMachine _1)
		{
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
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60012D1")]
		[Address(RVA = "0x1A6F670", Offset = "0x1A6B670", Length = "0x68")]
		private void SetStateMachine(IAsyncStateMachine _1)
		{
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
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60012D3")]
		[Address(RVA = "0x1A6FB98", Offset = "0x1A6BB98", Length = "0x68")]
		private void SetStateMachine(IAsyncStateMachine _1)
		{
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
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60012D5")]
		[Address(RVA = "0x1A6FE70", Offset = "0x1A6BE70", Length = "0x68")]
		private void SetStateMachine(IAsyncStateMachine _1)
		{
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
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60012D7")]
		[Address(RVA = "0x1A702C0", Offset = "0x1A6C2C0", Length = "0x68")]
		private void SetStateMachine(IAsyncStateMachine _1)
		{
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
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60012D9")]
		[Address(RVA = "0x1A706A4", Offset = "0x1A6C6A4", Length = "0x68")]
		private void SetStateMachine(IAsyncStateMachine _1)
		{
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
	[field: Token(Token = "0x40017C8")]
	public static ProductUserId User
	{
		[Token(Token = "0x60012BC")]
		[Address(RVA = "0x1A6E354", Offset = "0x1A6A354", Length = "0x48")]
		get;
		[Token(Token = "0x60012BD")]
		[Address(RVA = "0x1A6E39C", Offset = "0x1A6A39C", Length = "0x58")]
		private set;
	}

	[AsyncStateMachine(typeof(_003CUse_003Ed__7))]
	[Token(Token = "0x60012BE")]
	[Address(RVA = "0x1A6CCDC", Offset = "0x1A68CDC", Length = "0xF4")]
	public static Task<string> Use(string _1, string _2)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CRenew_003Ed__8))]
	[Token(Token = "0x60012BF")]
	[Address(RVA = "0x1A6C76C", Offset = "0x1A6876C", Length = "0xC4")]
	public static Task Renew(string _1)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CConnect_003Ed__9))]
	[Token(Token = "0x60012C0")]
	[Address(RVA = "0x1A6E3F4", Offset = "0x1A6A3F4", Length = "0xE0")]
	private static Task<ProductUserId> Connect(string _1)
	{
		return null;
	}

	[Token(Token = "0x60012C1")]
	[Address(RVA = "0x1A6E4D4", Offset = "0x1A6A4D4", Length = "0x160")]
	private static Task<LoginCallbackInfo> Enter(string _1)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CLink_003Ed__11))]
	[Token(Token = "0x60012C2")]
	[Address(RVA = "0x1A6E63C", Offset = "0x1A6A63C", Length = "0xD8")]
	private static Task<bool> Link(ContinuanceToken _1)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CCreate_003Ed__12))]
	[Token(Token = "0x60012C3")]
	[Address(RVA = "0x1A6E714", Offset = "0x1A6A714", Length = "0xD8")]
	private static Task<ProductUserId> Create(ContinuanceToken _1)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CWaitForEpic_003Ed__13))]
	[Token(Token = "0x60012C4")]
	[Address(RVA = "0x1A6E7EC", Offset = "0x1A6A7EC", Length = "0xB0")]
	private static Task WaitForEpic()
	{
		return null;
	}

	[Token(Token = "0x60012C5")]
	[Address(RVA = "0x1A6E89C", Offset = "0x1A6A89C", Length = "0x110")]
	private static string CopyToken(ProductUserId _1)
	{
		return null;
	}

	[Token(Token = "0x60012C6")]
	[Address(RVA = "0x1A6E9AC", Offset = "0x1A6A9AC", Length = "0x114")]
	private static ApiException Fail(Result _1)
	{
		return null;
	}
}
