using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003A0")]
internal struct CopyModInfoOptionsInternal : ISettable<CopyModInfoOptions>, IDisposable
{
	[Token(Token = "0x4000A60")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000A61")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000A62")]
	[FieldOffset(Offset = "0x10")]
	private ModEnumerationType m_Type;

	[Token(Token = "0x6001085")]
	[Address(RVA = "0x1B80424", Offset = "0x1B7C424", Length = "0x88")]
	public void Set(ref CopyModInfoOptions other)
	{
	}

	[Token(Token = "0x6001086")]
	[Address(RVA = "0x1B804AC", Offset = "0x1B7C4AC", Length = "0x58")]
	public void Dispose()
	{
	}
}
