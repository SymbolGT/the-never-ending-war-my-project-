using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x200067F")]
internal struct AddNotifyLoginStatusChangedOptionsInternal : ISettable<AddNotifyLoginStatusChangedOptions>, IDisposable
{
	[Token(Token = "0x400119A")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001B56")]
	[Address(RVA = "0x1BAEEE0", Offset = "0x1BAAEE0", Length = "0xC")]
	public void Set(ref AddNotifyLoginStatusChangedOptions other)
	{
	}

	[Token(Token = "0x6001B57")]
	[Address(RVA = "0x1BAEEEC", Offset = "0x1BAAEEC", Length = "0x4")]
	public void Dispose()
	{
	}
}
