using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007C7")]
internal struct CopyUserAuthTokenOptionsInternal : ISettable<CopyUserAuthTokenOptions>, IDisposable
{
	[Token(Token = "0x40015B0")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6002061")]
	[Address(RVA = "0x1BC30E8", Offset = "0x1BBF0E8", Length = "0xC")]
	public void Set(ref CopyUserAuthTokenOptions other)
	{
	}

	[Token(Token = "0x6002062")]
	[Address(RVA = "0x1BC4378", Offset = "0x1BC0378", Length = "0x4")]
	public void Dispose()
	{
	}
}
