using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000340")]
public struct PresenceModificationSetTemplateDataOptions
{
	[Token(Token = "0x17000332")]
	[field: Token(Token = "0x400096E")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String Key
	{
		[Token(Token = "0x6000F04")]
		[Address(RVA = "0x1B79F98", Offset = "0x1B75F98", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000F05")]
		[Address(RVA = "0x1B79FA0", Offset = "0x1B75FA0", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000333")]
	[field: Token(Token = "0x400096F")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe PresenceModificationSetTemplateDataOptionsValue Value
	{
		[CompilerGenerated]
		[Token(Token = "0x6000F06")]
		[Address(RVA = "0x1B79FA8", Offset = "0x1B75FA8", Length = "0x14")]
		readonly get
		{
			PresenceModificationSetTemplateDataOptionsValue presenceModificationSetTemplateDataOptionsValue = default;
			((PresenceModificationSetTemplateDataOptionsValue*)(nint)presenceModificationSetTemplateDataOptionsValue)->m_AsInt32 = (int?)field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Presence.PresenceModificationSetTemplateDataOptions)+18]
			((PresenceModificationSetTemplateDataOptionsValue*)(nint)presenceModificationSetTemplateDataOptionsValue)->m_ValueType = (PresenceModificationTemplateType)0;
			return (PresenceModificationSetTemplateDataOptionsValue)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6000F07")]
		[Address(RVA = "0x1B79FBC", Offset = "0x1B75FBC", Length = "0x24")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			_ = value.m_ValueType;
			field = value.m_AsInt32;
			// not recovered: Method not found @1833880
		}
	}
}
