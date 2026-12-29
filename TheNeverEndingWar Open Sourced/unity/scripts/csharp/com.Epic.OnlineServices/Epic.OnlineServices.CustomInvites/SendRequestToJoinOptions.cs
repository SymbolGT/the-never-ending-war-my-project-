using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000678")]
public struct SendRequestToJoinOptions
{
	[Token(Token = "0x17000695")]
	[field: Token(Token = "0x400118F")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001B48")]
		[Address(RVA = "0x1BAEDC8", Offset = "0x1BAADC8", Length = "0x8")]
		get;
		[Token(Token = "0x6001B49")]
		[Address(RVA = "0x1BAEDD0", Offset = "0x1BAADD0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000696")]
	[field: Token(Token = "0x4001190")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x6001B4A")]
		[Address(RVA = "0x1BAEDD8", Offset = "0x1BAADD8", Length = "0x8")]
		get;
		[Token(Token = "0x6001B4B")]
		[Address(RVA = "0x1BAEDE0", Offset = "0x1BAADE0", Length = "0x8")]
		set;
	}
}
