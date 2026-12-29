using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x200069A")]
internal struct DeleteDeviceIdOptionsInternal : ISettable<DeleteDeviceIdOptions>, IDisposable
{
	[Token(Token = "0x40011EC")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001BBE")]
	[Address(RVA = "0x1BB1734", Offset = "0x1BAD734", Length = "0xC")]
	public void Set(ref DeleteDeviceIdOptions other)
	{
	}

	[Token(Token = "0x6001BBF")]
	[Address(RVA = "0x1BB1740", Offset = "0x1BAD740", Length = "0x4")]
	public void Dispose()
	{
	}
}
