using System;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x20000A1")]
internal struct SetToggleFriendsKeyOptionsInternal : ISettable<SetToggleFriendsKeyOptions>, IDisposable
{
	[Token(Token = "0x4000302")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000303")]
	[FieldOffset(Offset = "0x4")]
	private KeyCombination m_KeyCombination;

	[Token(Token = "0x6000509")]
	[Address(RVA = "0x1B4D9A4", Offset = "0x1B499A4", Length = "0x14")]
	public void Set(ref SetToggleFriendsKeyOptions other)
	{
		m_ApiVersion = 1;
		m_KeyCombination = other.KeyCombination__BackingField;
	}

	[Token(Token = "0x600050A")]
	[Address(RVA = "0x1B4D9B8", Offset = "0x1B499B8", Length = "0x4")]
	public void Dispose()
	{
	}
}
