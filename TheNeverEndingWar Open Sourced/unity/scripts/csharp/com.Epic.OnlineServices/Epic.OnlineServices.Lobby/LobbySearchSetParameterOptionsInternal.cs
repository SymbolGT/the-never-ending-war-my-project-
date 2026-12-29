using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200047A")]
internal struct LobbySearchSetParameterOptionsInternal : ISettable<LobbySearchSetParameterOptions>, IDisposable
{
	[Token(Token = "0x4000CFE")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000CFF")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Parameter;

	[Token(Token = "0x4000D00")]
	[FieldOffset(Offset = "0x10")]
	private ComparisonOp m_ComparisonOp;

	[Token(Token = "0x60013BC")]
	[Address(RVA = "0x1B8E0FC", Offset = "0x1B8A0FC", Length = "0xC0")]
	public void Set(ref LobbySearchSetParameterOptions other)
	{
	}

	[Token(Token = "0x60013BD")]
	[Address(RVA = "0x1B8E934", Offset = "0x1B8A934", Length = "0x58")]
	public void Dispose()
	{
	}
}
