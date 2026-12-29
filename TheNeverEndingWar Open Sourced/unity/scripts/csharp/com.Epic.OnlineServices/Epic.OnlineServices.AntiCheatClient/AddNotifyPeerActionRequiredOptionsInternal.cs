using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000758")]
internal struct AddNotifyPeerActionRequiredOptionsInternal : ISettable<AddNotifyPeerActionRequiredOptions>, IDisposable
{
	[Token(Token = "0x400142A")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001E8E")]
	[Address(RVA = "0x1BBB8E4", Offset = "0x1BB78E4", Length = "0xC")]
	public void Set(ref AddNotifyPeerActionRequiredOptions other)
	{
	}

	[Token(Token = "0x6001E8F")]
	[Address(RVA = "0x1BBB8F0", Offset = "0x1BB78F0", Length = "0x4")]
	public void Dispose()
	{
	}
}
