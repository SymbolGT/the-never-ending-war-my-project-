using System;
using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Metrics;

[StructLayout((LayoutKind)2)]
[Token(Token = "0x20003CA")]
internal struct EndPlayerSessionOptionsAccountIdInternal : ISettable<EndPlayerSessionOptionsAccountId>, IDisposable
{
	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4000AD0")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private IntPtr m_Epic;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4000AD1")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private IntPtr m_External;

	[Token(Token = "0x6001134")]
	[Address(RVA = "0x1B83568", Offset = "0x1B7F568", Length = "0xC8")]
	public void Set(ref EndPlayerSessionOptionsAccountId other)
	{
	}

	[Token(Token = "0x6001135")]
	[Address(RVA = "0x1B83630", Offset = "0x1B7F630", Length = "0x64")]
	public void Dispose()
	{
	}
}
