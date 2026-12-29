using System;
using Cpp2ILInjected;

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
	}

	[Token(Token = "0x6000EFF")]
	[Address(RVA = "0x1B79F2C", Offset = "0x1B75F2C", Length = "0x58")]
	public void Dispose()
	{
	}
}
