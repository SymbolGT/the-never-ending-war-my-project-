using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2ILInjected;
using UnityEngine.Networking;

namespace Deloadify;

[Token(Token = "0x2000291")]
public static class Vault
{
	[CompilerGenerated]
	[Token(Token = "0x2000292")]
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		[Token(Token = "0x400191F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string key;

		[Token(Token = "0x4001920")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public string name;

		[Token(Token = "0x4001921")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public byte[] data;

		[Token(Token = "0x60013DE")]
		[Address(RVA = "0x1A82264", Offset = "0x1A7E264", Length = "0x8")]
		public _003C_003Ec__DisplayClass2_0()
		{
		}

		[Token(Token = "0x60013DF")]
		[Address(RVA = "0x1A8226C", Offset = "0x1A7E26C", Length = "0x10")]
		internal byte[] _003CLoad_003Eb__0()
		{
			return null;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000294")]
	private struct _003CLoad_003Ed__2 : IAsyncStateMachine
	{
		[Token(Token = "0x4001923")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4001924")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<byte[]> _003C_003Et__builder;

		[Token(Token = "0x4001925")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string name;

		[Token(Token = "0x4001926")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private _003C_003Ec__DisplayClass2_0 _003C_003E8__1;

		[Token(Token = "0x4001927")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x4001928")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter<byte[]> _003C_003Eu__2;

		[Token(Token = "0x60013E2")]
		[Address(RVA = "0x1A822A0", Offset = "0x1A7E2A0", Length = "0x6B8")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60013E3")]
		[Address(RVA = "0x1A82958", Offset = "0x1A7E958", Length = "0x68")]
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
	[Token(Token = "0x2000295")]
	private struct _003CRead_003Ed__3 : IAsyncStateMachine
	{
		[Token(Token = "0x4001929")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400192A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<byte[]> _003C_003Et__builder;

		[Token(Token = "0x400192B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string path;

		[Token(Token = "0x400192C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private UnityWebRequest _003Crequest_003E5__2;

		[Token(Token = "0x400192D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<bool> _003C_003Eu__1;

		[Token(Token = "0x60013E4")]
		[Address(RVA = "0x1A829C0", Offset = "0x1A7E9C0", Length = "0x620")]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60013E5")]
		[Address(RVA = "0x1A82FE0", Offset = "0x1A7EFE0", Length = "0x68")]
		private void SetStateMachine(IAsyncStateMachine _1)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[Token(Token = "0x400191D")]
	private const int MacSize = 32;

	[Token(Token = "0x400191E")]
	private const int IvSize = 16;

	[AsyncStateMachine(typeof(_003CLoad_003Ed__2))]
	[Token(Token = "0x60013D9")]
	[Address(RVA = "0x1A81858", Offset = "0x1A7D858", Length = "0xD8")]
	public static Task<byte[]> Load(string _1)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CRead_003Ed__3))]
	[Token(Token = "0x60013DA")]
	[Address(RVA = "0x1A81930", Offset = "0x1A7D930", Length = "0xDC")]
	private static Task<byte[]> Read(string _1)
	{
		return null;
	}

	[Token(Token = "0x60013DB")]
	[Address(RVA = "0x1A81A0C", Offset = "0x1A7DA0C", Length = "0x5AC")]
	internal static byte[] Open(string _1, string _2, byte[] _3)
	{
		return null;
	}

	[Token(Token = "0x60013DC")]
	[Address(RVA = "0x1A820D0", Offset = "0x1A7E0D0", Length = "0x194")]
	private static byte[] Hash(byte[] _1, byte[] _2)
	{
		return null;
	}

	[Token(Token = "0x60013DD")]
	[Address(RVA = "0x1A81FB8", Offset = "0x1A7DFB8", Length = "0x118")]
	private static byte[] FromHex(string _1)
	{
		return null;
	}
}
