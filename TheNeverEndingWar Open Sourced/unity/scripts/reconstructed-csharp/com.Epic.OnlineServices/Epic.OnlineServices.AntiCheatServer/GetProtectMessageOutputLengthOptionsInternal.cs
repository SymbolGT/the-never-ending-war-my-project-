using System;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x20006FC")]
internal struct GetProtectMessageOutputLengthOptionsInternal : ISettable<GetProtectMessageOutputLengthOptions>, IDisposable
{
	[Token(Token = "0x40012B3")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40012B4")]
	[FieldOffset(Offset = "0x4")]
	private uint m_DataLengthBytes;

	[Token(Token = "0x6001D40")]
	[Address(RVA = "0x1BB7984", Offset = "0x1BB3984", Length = "0x14")]
	public void Set(ref GetProtectMessageOutputLengthOptions other)
	{
		m_ApiVersion = 1;
		m_DataLengthBytes = other.DataLengthBytes__BackingField;
	}

	[Token(Token = "0x6001D41")]
	[Address(RVA = "0x1BB924C", Offset = "0x1BB524C", Length = "0x4")]
	public void Dispose()
	{
	}
}
