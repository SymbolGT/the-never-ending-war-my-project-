using System;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000744")]
internal struct QuatInternal : ISettable<Quat>, IDisposable
{
	[Token(Token = "0x4001402")]
	[FieldOffset(Offset = "0x0")]
	private float m_w;

	[Token(Token = "0x4001403")]
	[FieldOffset(Offset = "0x4")]
	private float m_x;

	[Token(Token = "0x4001404")]
	[FieldOffset(Offset = "0x8")]
	private float m_y;

	[Token(Token = "0x4001405")]
	[FieldOffset(Offset = "0xC")]
	private float m_z;

	[Token(Token = "0x6001E5E")]
	[Address(RVA = "0x1BBB520", Offset = "0x1BB7520", Length = "0x24")]
	public void Set(ref Quat other)
	{
		m_w = other.w__BackingField;
		m_x = other.x__BackingField;
		m_y = other.y__BackingField;
		m_z = other.z__BackingField;
	}

	[Token(Token = "0x6001E5F")]
	[Address(RVA = "0x1BBB544", Offset = "0x1BB7544", Length = "0x4")]
	public void Dispose()
	{
	}
}
