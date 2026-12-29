using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000752")]
internal struct AddNotifyClientIntegrityViolatedOptionsInternal : ISettable<AddNotifyClientIntegrityViolatedOptions>, IDisposable
{
	[Token(Token = "0x4001427")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001E88")]
	[Address(RVA = "0x1BBB8B4", Offset = "0x1BB78B4", Length = "0xC")]
	public void Set(ref AddNotifyClientIntegrityViolatedOptions other)
	{
	}

	[Token(Token = "0x6001E89")]
	[Address(RVA = "0x1BBB8C0", Offset = "0x1BB78C0", Length = "0x4")]
	public void Dispose()
	{
	}
}
