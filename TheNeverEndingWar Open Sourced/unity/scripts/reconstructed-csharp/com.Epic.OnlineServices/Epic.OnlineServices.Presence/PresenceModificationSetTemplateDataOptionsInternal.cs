using System;
using System.Runtime.CompilerServices;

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
	public unsafe void Set(ref PresenceModificationSetTemplateDataOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.Key__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<PresenceModificationSetTemplateDataOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		object obj = default;
		PresenceModificationSetTemplateDataOptionsValue? presenceModificationSetTemplateDataOptionsValue = (PresenceModificationSetTemplateDataOptionsValue)(&obj);
		object obj2 = default;
		Helper.Set((PresenceModificationSetTemplateDataOptionsValue?)(object)(&obj2), ref System.Runtime.CompilerServices.Unsafe.As<PresenceModificationSetTemplateDataOptionsInternal, PresenceModificationSetTemplateDataOptionsValueInternal>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.Presence.PresenceModificationSetTemplateDataOptions&)+18]
		m_ValueType = (PresenceModificationTemplateType)0;
	}

	[Token(Token = "0x6000F09")]
	[Address(RVA = "0x1B79FE0", Offset = "0x1B75FE0", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<PresenceModificationSetTemplateDataOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<PresenceModificationSetTemplateDataOptionsInternal, PresenceModificationSetTemplateDataOptionsValueInternal>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
