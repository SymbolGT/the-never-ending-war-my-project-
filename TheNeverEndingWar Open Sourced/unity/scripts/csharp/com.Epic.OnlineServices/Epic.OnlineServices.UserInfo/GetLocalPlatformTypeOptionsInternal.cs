using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x200003C")]
internal struct GetLocalPlatformTypeOptionsInternal : ISettable<GetLocalPlatformTypeOptions>, IDisposable
{
	[Token(Token = "0x40001A9")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x60003AB")]
	[Address(RVA = "0x1B485B4", Offset = "0x1B445B4", Length = "0xC")]
	public void Set(ref GetLocalPlatformTypeOptions other)
	{
	}

	[Token(Token = "0x60003AC")]
	[Address(RVA = "0x1B485C0", Offset = "0x1B445C0", Length = "0x4")]
	public void Dispose()
	{
	}
}
