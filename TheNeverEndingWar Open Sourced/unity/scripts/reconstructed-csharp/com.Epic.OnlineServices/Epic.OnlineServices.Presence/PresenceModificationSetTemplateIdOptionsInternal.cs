using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000345")]
internal struct PresenceModificationSetTemplateIdOptionsInternal : ISettable<PresenceModificationSetTemplateIdOptions>, IDisposable
{
	[Token(Token = "0x400097A")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400097B")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_TemplateId;

	[Token(Token = "0x6000F16")]
	[Address(RVA = "0x1B79C84", Offset = "0x1B75C84", Length = "0x7C")]
	public void Set(ref PresenceModificationSetTemplateIdOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.TemplateId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<PresenceModificationSetTemplateIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x6000F17")]
	[Address(RVA = "0x1B7A2E8", Offset = "0x1B762E8", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<PresenceModificationSetTemplateIdOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
