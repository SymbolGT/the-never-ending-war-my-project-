using System;
using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Metrics;

[StructLayout((LayoutKind)2)]
[Token(Token = "0x20003C6")]
internal struct BeginPlayerSessionOptionsAccountIdInternal : ISettable<BeginPlayerSessionOptionsAccountId>, IDisposable
{
	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4000AC7")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private IntPtr m_Epic;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4000AC8")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private IntPtr m_External;

	[Token(Token = "0x6001126")]
	[Address(RVA = "0x1B83154", Offset = "0x1B7F154", Length = "0xC8")]
	public void Set(ref BeginPlayerSessionOptionsAccountId other)
	{
	}

	[Token(Token = "0x6001127")]
	[Address(RVA = "0x1B8321C", Offset = "0x1B7F21C", Length = "0x64")]
	public void Dispose()
	{
	}
}
