using System;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x200084D")]
internal struct StatThresholdsInternal : IGettable<StatThresholds>
{
	[Token(Token = "0x400172C")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400172D")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Name;

	[Token(Token = "0x400172E")]
	[FieldOffset(Offset = "0x10")]
	private int m_Threshold;

	[Token(Token = "0x6002291")]
	[Address(RVA = "0x1BCC784", Offset = "0x1BC8784", Length = "0x90")]
	public void Get(out StatThresholds other)
	{
		other.Name__BackingField = null;
		other.Threshold__BackingField = 0;
		Helper.Get(m_Name, out Utf8String to);
		other.Name__BackingField = to;
		// not recovered: Method not found @1833880
		other.Threshold__BackingField = m_Threshold;
	}
}
