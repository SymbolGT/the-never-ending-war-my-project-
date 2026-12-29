using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003D9")]
internal struct AddNotifyLeaveLobbyRequestedOptionsInternal : ISettable<AddNotifyLeaveLobbyRequestedOptions>, IDisposable
{
	[Token(Token = "0x4000B0F")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001150")]
	[Address(RVA = "0x1B83E8C", Offset = "0x1B7FE8C", Length = "0xC")]
	public void Set(ref AddNotifyLeaveLobbyRequestedOptions other)
	{
	}

	[Token(Token = "0x6001151")]
	[Address(RVA = "0x1B83E98", Offset = "0x1B7FE98", Length = "0x4")]
	public void Dispose()
	{
	}
}
