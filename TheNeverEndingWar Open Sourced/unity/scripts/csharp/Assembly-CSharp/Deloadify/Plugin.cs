using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2ILInjected;
using UnityEngine;

namespace Deloadify;

[Token(Token = "0x200027E")]
internal static class Plugin
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000280")]
	private struct _003CRun_003Ed__1 : IAsyncStateMachine
	{
		[Token(Token = "0x40018E3")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40018E4")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		[Token(Token = "0x40018E5")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string method;

		[Token(Token = "0x40018E6")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public object[] values;

		[Token(Token = "0x40018E7")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		public string name;

		[Token(Token = "0x40018E8")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter<string> _003C_003Eu__1;

		[Token(Token = "0x6001392")]
		[Address(RVA = "0x1A7F02C", Offset = "0x1A7B02C", Length = "0x5B8")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001393")]
		[Address(RVA = "0x1A7F5E4", Offset = "0x1A7B5E4", Length = "0x68")]
		private void SetStateMachine(IAsyncStateMachine _1)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[Token(Token = "0x40018DF")]
	private static readonly Dictionary<string, AndroidJavaClass> plugins;

	[AsyncStateMachine(typeof(_003CRun_003Ed__1))]
	[Token(Token = "0x600138D")]
	[Address(RVA = "0x1A6E090", Offset = "0x1A6A090", Length = "0x108")]
	public static Task<string> Run(string _1, string _2, params object[] _3)
	{
		return null;
	}

	[Token(Token = "0x600138E")]
	[Address(RVA = "0x1A7EE14", Offset = "0x1A7AE14", Length = "0x114")]
	private static string Call(AndroidJavaClass _1, string _2, object[] _3)
	{
		return null;
	}
}
