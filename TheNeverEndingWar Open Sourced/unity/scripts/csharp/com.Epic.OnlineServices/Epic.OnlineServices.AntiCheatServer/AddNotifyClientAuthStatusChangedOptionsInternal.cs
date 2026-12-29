using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x20006F3")]
internal struct AddNotifyClientAuthStatusChangedOptionsInternal : ISettable<AddNotifyClientAuthStatusChangedOptions>, IDisposable
{
	[Token(Token = "0x4001297")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001D10")]
	[Address(RVA = "0x1BB7024", Offset = "0x1BB3024", Length = "0xC")]
	public void Set(ref AddNotifyClientAuthStatusChangedOptions other)
	{
	}

	[Token(Token = "0x6001D11")]
	[Address(RVA = "0x1BB7030", Offset = "0x1BB3030", Length = "0x4")]
	public void Dispose()
	{
	}
}
