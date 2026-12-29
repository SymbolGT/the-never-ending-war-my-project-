using System;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000099")]
internal struct RectInternal : ISettable<Rect>, IDisposable
{
	[Token(Token = "0x40002DD")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40002DE")]
	[FieldOffset(Offset = "0x4")]
	private int m_X;

	[Token(Token = "0x40002DF")]
	[FieldOffset(Offset = "0x8")]
	private int m_Y;

	[Token(Token = "0x40002E0")]
	[FieldOffset(Offset = "0xC")]
	private uint m_Width;

	[Token(Token = "0x40002E1")]
	[FieldOffset(Offset = "0x10")]
	private uint m_Height;

	[Token(Token = "0x60004E3")]
	[Address(RVA = "0x1B4D77C", Offset = "0x1B4977C", Length = "0x2C")]
	public void Set(ref Rect other)
	{
		m_ApiVersion = 1;
		m_X = other.X__BackingField;
		m_Y = other.Y__BackingField;
		m_Width = other.Width__BackingField;
		m_Height = other.Height__BackingField;
	}

	[Token(Token = "0x60004E4")]
	[Address(RVA = "0x1B4D7A8", Offset = "0x1B497A8", Length = "0x4")]
	public void Dispose()
	{
	}
}
