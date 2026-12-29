using System;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x200074E")]
internal struct Vec3fInternal : ISettable<Vec3f>, IDisposable
{
	[Token(Token = "0x4001421")]
	[FieldOffset(Offset = "0x0")]
	private float m_x;

	[Token(Token = "0x4001422")]
	[FieldOffset(Offset = "0x4")]
	private float m_y;

	[Token(Token = "0x4001423")]
	[FieldOffset(Offset = "0x8")]
	private float m_z;

	[Token(Token = "0x6001E82")]
	[Address(RVA = "0x1BBB7B0", Offset = "0x1BB77B0", Length = "0x1C")]
	public void Set(ref Vec3f other)
	{
		m_x = other.x__BackingField;
		m_y = other.y__BackingField;
		m_z = other.z__BackingField;
	}

	[Token(Token = "0x6001E83")]
	[Address(RVA = "0x1BBB7CC", Offset = "0x1BB77CC", Length = "0x4")]
	public void Dispose()
	{
	}
}
