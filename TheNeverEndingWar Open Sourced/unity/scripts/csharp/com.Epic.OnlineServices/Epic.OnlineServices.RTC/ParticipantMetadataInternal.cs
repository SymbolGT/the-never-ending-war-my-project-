using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002F1")]
internal struct ParticipantMetadataInternal : IGettable<ParticipantMetadata>
{
	[Token(Token = "0x4000893")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000894")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Key;

	[Token(Token = "0x4000895")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Value;

	[Token(Token = "0x6000DD5")]
	[Address(RVA = "0x1B74390", Offset = "0x1B70390", Length = "0xB4")]
	public void Get(out ParticipantMetadata other)
	{
		other = default;
	}
}
