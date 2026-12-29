using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2ILInjected;

namespace Deloadify;

[Serializable]
[Token(Token = "0x200027A")]
public class HeadsetInfo
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x200027B")]
	private struct _003CRead_003Ed__2 : IAsyncStateMachine
	{
		[Token(Token = "0x40018BA")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40018BB")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<HeadsetInfo> _003C_003Et__builder;

		[Token(Token = "0x40018BC")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private HeadsetInfo _003Cinfo_003E5__2;

		[Token(Token = "0x40018BD")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter<string> _003C_003Eu__1;

		[Token(Token = "0x6001376")]
		[Address(RVA = "0x1A7D0F0", Offset = "0x1A790F0", Length = "0x468")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001377")]
		[Address(RVA = "0x1A7D558", Offset = "0x1A79558", Length = "0x68")]
		private void SetStateMachine(IAsyncStateMachine _1)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[Token(Token = "0x40018B8")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
	public string patch;

	[Token(Token = "0x40018B9")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
	public string model;

	[AsyncStateMachine(typeof(_003CRead_003Ed__2))]
	[Token(Token = "0x6001374")]
	[Address(RVA = "0x1A7B078", Offset = "0x1A77078", Length = "0xC4")]
	internal static Task<HeadsetInfo> Read()
	{
		return null;
	}

	[Token(Token = "0x6001375")]
	[Address(RVA = "0x1A7D088", Offset = "0x1A79088", Length = "0x68")]
	public HeadsetInfo()
	{
	}
}
