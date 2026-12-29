using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x20006F5")]
internal struct AddNotifyMessageToClientOptionsInternal : ISettable<AddNotifyMessageToClientOptions>, IDisposable
{
	[Token(Token = "0x4001298")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001D12")]
	[Address(RVA = "0x1BB7034", Offset = "0x1BB3034", Length = "0xC")]
	public void Set(ref AddNotifyMessageToClientOptions other)
	{
	}

	[Token(Token = "0x6001D13")]
	[Address(RVA = "0x1BB7040", Offset = "0x1BB3040", Length = "0x4")]
	public void Dispose()
	{
	}
}
