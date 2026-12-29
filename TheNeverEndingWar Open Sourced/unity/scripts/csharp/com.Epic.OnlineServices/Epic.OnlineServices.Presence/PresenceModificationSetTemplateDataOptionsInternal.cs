using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000341")]
internal struct PresenceModificationSetTemplateDataOptionsInternal : ISettable<PresenceModificationSetTemplateDataOptions>, IDisposable
{
	[Token(Token = "0x4000970")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000971")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Key;

	[Token(Token = "0x4000972")]
	[FieldOffset(Offset = "0x10")]
	private PresenceModificationSetTemplateDataOptionsValueInternal m_Value;

	[Token(Token = "0x4000973")]
	[FieldOffset(Offset = "0x18")]
	private PresenceModificationTemplateType m_ValueType;

	[Token(Token = "0x6000F08")]
	[Address(RVA = "0x1B79B18", Offset = "0x1B75B18", Length = "0xD0")]
	public void Set(ref PresenceModificationSetTemplateDataOptions other)
	{
	}

	[Token(Token = "0x6000F09")]
	[Address(RVA = "0x1B79FE0", Offset = "0x1B75FE0", Length = "0x64")]
	public void Dispose()
	{
	}
}
