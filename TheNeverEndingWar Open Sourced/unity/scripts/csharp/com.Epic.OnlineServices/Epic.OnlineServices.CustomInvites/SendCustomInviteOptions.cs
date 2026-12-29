using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000672")]
public struct SendCustomInviteOptions
{
	[Token(Token = "0x17000687")]
	[field: Token(Token = "0x4001175")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001B26")]
		[Address(RVA = "0x1BAEA2C", Offset = "0x1BAAA2C", Length = "0x8")]
		get;
		[Token(Token = "0x6001B27")]
		[Address(RVA = "0x1BAEA34", Offset = "0x1BAAA34", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000688")]
	[field: Token(Token = "0x4001176")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId[] TargetUserIds
	{
		[Token(Token = "0x6001B28")]
		[Address(RVA = "0x1BAEA3C", Offset = "0x1BAAA3C", Length = "0x8")]
		get;
		[Token(Token = "0x6001B29")]
		[Address(RVA = "0x1BAEA44", Offset = "0x1BAAA44", Length = "0x8")]
		set;
	}
}
