using System;
using System.Runtime.CompilerServices;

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
	public unsafe void Get(out ParticipantMetadata other)
	{
		other.Key__BackingField = null;
		other.Value__BackingField = null;
		Helper.Get(m_Key, out Utf8String to);
		other.Key__BackingField = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_Value, out Utf8String to2);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to2;
		// not recovered: Method not found @1833880
	}
}
