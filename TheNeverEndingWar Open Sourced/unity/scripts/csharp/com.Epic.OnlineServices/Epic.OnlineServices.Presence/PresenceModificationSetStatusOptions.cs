using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x200033E")]
public struct PresenceModificationSetStatusOptions
{
	[Token(Token = "0x17000331")]
	[field: Token(Token = "0x400096B")]
	[field: FieldOffset(Offset = "0x0")]
	public Status Status
	{
		[Token(Token = "0x6000F00")]
		[Address(RVA = "0x1B79F84", Offset = "0x1B75F84", Length = "0x8")]
		get;
		[Token(Token = "0x6000F01")]
		[Address(RVA = "0x1B79F8C", Offset = "0x1B75F8C", Length = "0x8")]
		set;
	}
}
