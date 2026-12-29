using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x200062F")]
internal struct AddNotifyRequestToJoinRejectedOptionsInternal : ISettable<AddNotifyRequestToJoinRejectedOptions>, IDisposable
{
	[Token(Token = "0x40010FB")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001A11")]
	[Address(RVA = "0x1BA8B20", Offset = "0x1BA4B20", Length = "0xC")]
	public void Set(ref AddNotifyRequestToJoinRejectedOptions other)
	{
	}

	[Token(Token = "0x6001A12")]
	[Address(RVA = "0x1BA8B2C", Offset = "0x1BA4B2C", Length = "0x4")]
	public void Dispose()
	{
	}
}
