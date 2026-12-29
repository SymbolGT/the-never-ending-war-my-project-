using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007BD")]
internal struct AddNotifyLoginStatusChangedOptionsInternal : ISettable<AddNotifyLoginStatusChangedOptions>, IDisposable
{
	[Token(Token = "0x400159C")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6002051")]
	[Address(RVA = "0x1BC2C68", Offset = "0x1BBEC68", Length = "0xC")]
	public void Set(ref AddNotifyLoginStatusChangedOptions other)
	{
	}

	[Token(Token = "0x6002052")]
	[Address(RVA = "0x1BC4228", Offset = "0x1BC0228", Length = "0x4")]
	public void Dispose()
	{
	}
}
