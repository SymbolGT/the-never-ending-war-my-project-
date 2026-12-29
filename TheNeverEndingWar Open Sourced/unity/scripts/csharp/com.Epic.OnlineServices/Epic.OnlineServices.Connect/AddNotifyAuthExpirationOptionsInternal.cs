using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x200067D")]
internal struct AddNotifyAuthExpirationOptionsInternal : ISettable<AddNotifyAuthExpirationOptions>, IDisposable
{
	[Token(Token = "0x4001199")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001B54")]
	[Address(RVA = "0x1BAEED0", Offset = "0x1BAAED0", Length = "0xC")]
	public void Set(ref AddNotifyAuthExpirationOptions other)
	{
	}

	[Token(Token = "0x6001B55")]
	[Address(RVA = "0x1BAEEDC", Offset = "0x1BAAEDC", Length = "0x4")]
	public void Dispose()
	{
	}
}
