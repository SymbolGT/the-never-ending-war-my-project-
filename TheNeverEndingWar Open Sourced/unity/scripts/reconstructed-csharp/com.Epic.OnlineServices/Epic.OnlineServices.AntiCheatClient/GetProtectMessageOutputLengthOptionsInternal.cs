using System;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000768")]
internal struct GetProtectMessageOutputLengthOptionsInternal : ISettable<GetProtectMessageOutputLengthOptions>, IDisposable
{
	[Token(Token = "0x400146D")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400146E")]
	[FieldOffset(Offset = "0x4")]
	private uint m_DataLengthBytes;

	[Token(Token = "0x6001EC2")]
	[Address(RVA = "0x1BBC8F8", Offset = "0x1BB88F8", Length = "0x14")]
	public void Set(ref GetProtectMessageOutputLengthOptions other)
	{
		m_ApiVersion = 1;
		m_DataLengthBytes = other.DataLengthBytes__BackingField;
	}

	[Token(Token = "0x6001EC3")]
	[Address(RVA = "0x1BBD8B4", Offset = "0x1BB98B4", Length = "0x4")]
	public void Dispose()
	{
	}
}
