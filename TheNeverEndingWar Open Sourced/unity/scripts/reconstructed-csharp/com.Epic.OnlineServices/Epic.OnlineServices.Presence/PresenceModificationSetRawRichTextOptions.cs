using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x200033C")]
public struct PresenceModificationSetRawRichTextOptions
{
	[Token(Token = "0x17000330")]
	[field: Token(Token = "0x4000968")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String RichText
	{
		[Token(Token = "0x6000EFC")]
		[Address(RVA = "0x1B79F1C", Offset = "0x1B75F1C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000EFD")]
		[Address(RVA = "0x1B79F24", Offset = "0x1B75F24", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
