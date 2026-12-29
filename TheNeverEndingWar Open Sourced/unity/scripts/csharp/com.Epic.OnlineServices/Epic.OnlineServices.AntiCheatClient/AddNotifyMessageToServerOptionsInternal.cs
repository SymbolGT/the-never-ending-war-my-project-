using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000756")]
internal struct AddNotifyMessageToServerOptionsInternal : ISettable<AddNotifyMessageToServerOptions>, IDisposable
{
	[Token(Token = "0x4001429")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001E8C")]
	[Address(RVA = "0x1BBB8D4", Offset = "0x1BB78D4", Length = "0xC")]
	public void Set(ref AddNotifyMessageToServerOptions other)
	{
	}

	[Token(Token = "0x6001E8D")]
	[Address(RVA = "0x1BBB8E0", Offset = "0x1BB78E0", Length = "0x4")]
	public void Dispose()
	{
	}
}
