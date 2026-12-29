using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x200033D")]
internal struct PresenceModificationSetRawRichTextOptionsInternal : ISettable<PresenceModificationSetRawRichTextOptions>, IDisposable
{
	[Token(Token = "0x4000969")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400096A")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_RichText;

	[Token(Token = "0x6000EFE")]
	[Address(RVA = "0x1B7994C", Offset = "0x1B7594C", Length = "0x7C")]
	public void Set(ref PresenceModificationSetRawRichTextOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.RichText__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<PresenceModificationSetRawRichTextOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}

	[Token(Token = "0x6000EFF")]
	[Address(RVA = "0x1B79F2C", Offset = "0x1B75F2C", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<PresenceModificationSetRawRichTextOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
