using System;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000847")]
internal struct PlayerStatInfoInternal : IGettable<PlayerStatInfo>
{
	[Token(Token = "0x4001719")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400171A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Name;

	[Token(Token = "0x400171B")]
	[FieldOffset(Offset = "0x10")]
	private int m_CurrentValue;

	[Token(Token = "0x400171C")]
	[FieldOffset(Offset = "0x14")]
	private int m_ThresholdValue;

	[Token(Token = "0x600227E")]
	[Address(RVA = "0x1BCC5A8", Offset = "0x1BC85A8", Length = "0x98")]
	public void Get(out PlayerStatInfo other)
	{
		other.Name__BackingField = null;
		other.CurrentValue__BackingField = 0;
		Helper.Get(m_Name, out Utf8String to);
		other.Name__BackingField = to;
		// not recovered: Method not found @1833880
		other.CurrentValue__BackingField = m_CurrentValue;
		other.ThresholdValue__BackingField = m_ThresholdValue;
	}
}
