using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x20006FA")]
internal struct EndSessionOptionsInternal : ISettable<EndSessionOptions>, IDisposable
{
	[Token(Token = "0x40012B1")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x6001D3C")]
	[Address(RVA = "0x1BB78D4", Offset = "0x1BB38D4", Length = "0xC")]
	public void Set(ref EndSessionOptions other)
	{
	}

	[Token(Token = "0x6001D3D")]
	[Address(RVA = "0x1BB9238", Offset = "0x1BB5238", Length = "0x4")]
	public void Dispose()
	{
	}
}
