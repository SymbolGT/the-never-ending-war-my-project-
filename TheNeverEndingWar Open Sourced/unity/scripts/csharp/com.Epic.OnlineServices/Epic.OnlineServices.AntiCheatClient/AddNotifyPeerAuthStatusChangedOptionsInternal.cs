using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x200075A")]
internal struct AddNotifyPeerAuthStatusChangedOptionsInternal : ISettable<AddNotifyPeerAuthStatusChangedOptions>, IDisposable
{
	[Token(Token = "0x400142B")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001E90")]
	[Address(RVA = "0x1BBB8F4", Offset = "0x1BB78F4", Length = "0xC")]
	public void Set(ref AddNotifyPeerAuthStatusChangedOptions other)
	{
	}

	[Token(Token = "0x6001E91")]
	[Address(RVA = "0x1BBB900", Offset = "0x1BB7900", Length = "0x4")]
	public void Dispose()
	{
	}
}
