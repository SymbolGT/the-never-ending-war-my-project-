using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004D7")]
public struct RejectInviteOptions
{
	[Token(Token = "0x170004CC")]
	[field: Token(Token = "0x4000D54")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String InviteId
	{
		[Token(Token = "0x6001502")]
		[Address(RVA = "0x1B94E58", Offset = "0x1B90E58", Length = "0x8")]
		get;
		[Token(Token = "0x6001503")]
		[Address(RVA = "0x1B94E60", Offset = "0x1B90E60", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170004CD")]
	[field: Token(Token = "0x4000D55")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001504")]
		[Address(RVA = "0x1B94E68", Offset = "0x1B90E68", Length = "0x8")]
		get;
		[Token(Token = "0x6001505")]
		[Address(RVA = "0x1B94E70", Offset = "0x1B90E70", Length = "0x8")]
		set;
	}
}
