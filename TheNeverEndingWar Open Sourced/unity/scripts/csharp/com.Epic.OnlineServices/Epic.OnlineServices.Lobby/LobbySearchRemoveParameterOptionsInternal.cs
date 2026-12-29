using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000474")]
internal struct LobbySearchRemoveParameterOptionsInternal : ISettable<LobbySearchRemoveParameterOptions>, IDisposable
{
	[Token(Token = "0x4000CF3")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000CF4")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Key;

	[Token(Token = "0x4000CF5")]
	[FieldOffset(Offset = "0x10")]
	private ComparisonOp m_ComparisonOp;

	[Token(Token = "0x60013AE")]
	[Address(RVA = "0x1B8DE0C", Offset = "0x1B89E0C", Length = "0x88")]
	public void Set(ref LobbySearchRemoveParameterOptions other)
	{
	}

	[Token(Token = "0x60013AF")]
	[Address(RVA = "0x1B8E820", Offset = "0x1B8A820", Length = "0x58")]
	public void Dispose()
	{
	}
}
