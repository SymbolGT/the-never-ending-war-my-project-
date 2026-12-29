using System;

namespace Epic.OnlineServices.Stats;

[Token(Token = "0x20000F7")]
internal struct StatInternal : IGettable<Stat>
{
	[Token(Token = "0x40003F5")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40003F6")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Name;

	[Token(Token = "0x40003F7")]
	[FieldOffset(Offset = "0x10")]
	private long m_StartTime;

	[Token(Token = "0x40003F8")]
	[FieldOffset(Offset = "0x18")]
	private long m_EndTime;

	[Token(Token = "0x40003F9")]
	[FieldOffset(Offset = "0x20")]
	private int m_Value;

	[Token(Token = "0x600067C")]
	[Address(RVA = "0x1B53FE4", Offset = "0x1B4FFE4", Length = "0xE0")]
	public void Get(out Stat other)
	{
		other.Name__BackingField = null;
		_ = 0;
		other.EndTime__BackingField = (DateTimeOffset?)(object)0;
		_ = 0;
		Helper.Get(m_Name, out Utf8String to);
		other.Name__BackingField = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_StartTime, out DateTimeOffset? to2);
		other.StartTime__BackingField = to2;
		_ = 0;
		Helper.Get(m_EndTime, out DateTimeOffset? to3);
		other.EndTime__BackingField = to3;
		_ = 0;
		other.Value__BackingField = m_Value;
	}
}
