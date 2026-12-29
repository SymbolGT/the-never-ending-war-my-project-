using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000362")]
internal struct DuplicateFileOptionsInternal : ISettable<DuplicateFileOptions>, IDisposable
{
	[Token(Token = "0x40009C7")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40009C8")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x40009C9")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_SourceFilename;

	[Token(Token = "0x40009CA")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_DestinationFilename;

	[Token(Token = "0x6000F80")]
	[Address(RVA = "0x1B7B298", Offset = "0x1B77298", Length = "0x9C")]
	public void Set(ref DuplicateFileOptions other)
	{
	}

	[Token(Token = "0x6000F81")]
	[Address(RVA = "0x1B7B334", Offset = "0x1B77334", Length = "0x70")]
	public void Dispose()
	{
	}
}
