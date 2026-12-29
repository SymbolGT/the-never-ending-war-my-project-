using System;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000730")]
internal struct LogPlayerReviveOptionsInternal : ISettable<LogPlayerReviveOptions>, IDisposable
{
	[Token(Token = "0x400138F")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001390")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_RevivedPlayerHandle;

	[Token(Token = "0x4001391")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ReviverPlayerHandle;

	[Token(Token = "0x6001DD6")]
	[Address(RVA = "0x1BB7E34", Offset = "0x1BB3E34", Length = "0x1C")]
	public void Set(ref LogPlayerReviveOptions other)
	{
		m_ApiVersion = 1;
		m_RevivedPlayerHandle = other.RevivedPlayerHandle__BackingField;
		m_ReviverPlayerHandle = other.ReviverPlayerHandle__BackingField;
	}

	[Token(Token = "0x6001DD7")]
	[Address(RVA = "0x1BBAB50", Offset = "0x1BB6B50", Length = "0x4")]
	public void Dispose()
	{
	}
}
