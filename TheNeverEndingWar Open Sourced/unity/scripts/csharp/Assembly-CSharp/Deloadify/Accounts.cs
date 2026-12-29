using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2ILInjected;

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
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60012A6")]
		[Address(RVA = "0x1A6C830", Offset = "0x1A68830", Length = "0x68")]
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
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60012A8")]
		[Address(RVA = "0x1A6CDD0", Offset = "0x1A68DD0", Length = "0x68")]
		private void SetStateMachine(IAsyncStateMachine _1)
		{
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
	public static Task<string> Use(Session _1)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CRenew_003Ed__1))]
	[Token(Token = "0x60012A3")]
	[Address(RVA = "0x1A6C320", Offset = "0x1A68320", Length = "0xC4")]
	public static Task Renew(Session _1)
	{
		return null;
	}

	[Token(Token = "0x60012A4")]
	[Address(RVA = "0x1A6C3E4", Offset = "0x1A683E4", Length = "0x4")]
	public static void Forget()
	{
	}
}
