using System;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x200009F")]
internal struct SetToggleFriendsButtonOptionsInternal : ISettable<SetToggleFriendsButtonOptions>, IDisposable
{
	[Token(Token = "0x40002FF")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000300")]
	[FieldOffset(Offset = "0x4")]
	private InputStateButtonFlags m_ButtonCombination;

	[Token(Token = "0x6000505")]
	[Address(RVA = "0x1B4D97C", Offset = "0x1B4997C", Length = "0x14")]
	public void Set(ref SetToggleFriendsButtonOptions other)
	{
		m_ApiVersion = 1;
		m_ButtonCombination = other.ButtonCombination__BackingField;
	}

	[Token(Token = "0x6000506")]
	[Address(RVA = "0x1B4D990", Offset = "0x1B49990", Length = "0x4")]
	public void Dispose()
	{
	}
}
