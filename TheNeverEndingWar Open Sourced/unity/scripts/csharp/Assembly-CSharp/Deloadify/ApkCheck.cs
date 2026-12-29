using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2ILInjected;

namespace Deloadify;

[Token(Token = "0x200023B")]
internal static class ApkCheck
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x200023C")]
	private struct _003CFind_003Ed__0 : IAsyncStateMachine
	{
		[Token(Token = "0x40017BC")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40017BD")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<List<string>> _003C_003Et__builder;

		[Token(Token = "0x40017BE")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private List<string> _003Cchanged_003E5__2;

		[Token(Token = "0x40017BF")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter<string> _003C_003Eu__1;

		[Token(Token = "0x60012B8")]
		[Address(RVA = "0x1A6DA18", Offset = "0x1A69A18", Length = "0x678")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60012B9")]
		[Address(RVA = "0x1A6E198", Offset = "0x1A6A198", Length = "0x68")]
		private void SetStateMachine(IAsyncStateMachine _1)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[AsyncStateMachine(typeof(_003CFind_003Ed__0))]
	[Token(Token = "0x60012B7")]
	[Address(RVA = "0x1A6D954", Offset = "0x1A69954", Length = "0xC4")]
	public static Task<List<string>> Find()
	{
		return null;
	}
}
