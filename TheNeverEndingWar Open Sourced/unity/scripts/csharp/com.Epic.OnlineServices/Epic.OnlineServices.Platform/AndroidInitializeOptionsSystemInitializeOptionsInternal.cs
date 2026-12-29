using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Platform;

[Token(Token = "0x200079B")]
internal struct AndroidInitializeOptionsSystemInitializeOptionsInternal : ISettable<AndroidInitializeOptionsSystemInitializeOptions>, IDisposable
{
	[Token(Token = "0x40014E6")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40014E7")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Reserved;

	[Token(Token = "0x40014E8")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_OptionalInternalDirectory;

	[Token(Token = "0x40014E9")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_OptionalExternalDirectory;

	[Token(Token = "0x6001F84")]
	[Address(RVA = "0x1BBFC7C", Offset = "0x1BBBC7C", Length = "0x94")]
	public void Set(ref AndroidInitializeOptionsSystemInitializeOptions other)
	{
	}

	[Token(Token = "0x6001F85")]
	[Address(RVA = "0x1BBFD10", Offset = "0x1BBBD10", Length = "0x70")]
	public void Dispose()
	{
	}
}
