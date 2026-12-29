using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000762")]
internal struct EndSessionOptionsInternal : ISettable<EndSessionOptions>, IDisposable
{
	[Token(Token = "0x4001465")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001EB6")]
	[Address(RVA = "0x1BBC68C", Offset = "0x1BB868C", Length = "0xC")]
	public void Set(ref EndSessionOptions other)
	{
	}

	[Token(Token = "0x6001EB7")]
	[Address(RVA = "0x1BBD878", Offset = "0x1BB9878", Length = "0x4")]
	public void Dispose()
	{
	}
}
