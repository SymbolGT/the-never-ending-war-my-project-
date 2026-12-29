using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000754")]
internal struct AddNotifyMessageToPeerOptionsInternal : ISettable<AddNotifyMessageToPeerOptions>, IDisposable
{
	[Token(Token = "0x4001428")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001E8A")]
	[Address(RVA = "0x1BBB8C4", Offset = "0x1BB78C4", Length = "0xC")]
	public void Set(ref AddNotifyMessageToPeerOptions other)
	{
	}

	[Token(Token = "0x6001E8B")]
	[Address(RVA = "0x1BBB8D0", Offset = "0x1BB78D0", Length = "0x4")]
	public void Dispose()
	{
	}
}
