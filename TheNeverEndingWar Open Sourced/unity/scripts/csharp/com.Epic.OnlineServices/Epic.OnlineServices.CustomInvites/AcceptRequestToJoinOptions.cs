using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000622")]
public struct AcceptRequestToJoinOptions
{
	[Token(Token = "0x17000646")]
	[field: Token(Token = "0x40010F1")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001A01")]
		[Address(RVA = "0x1BA89C0", Offset = "0x1BA49C0", Length = "0x8")]
		get;
		[Token(Token = "0x6001A02")]
		[Address(RVA = "0x1BA89C8", Offset = "0x1BA49C8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000647")]
	[field: Token(Token = "0x40010F2")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x6001A03")]
		[Address(RVA = "0x1BA89D0", Offset = "0x1BA49D0", Length = "0x8")]
		get;
		[Token(Token = "0x6001A04")]
		[Address(RVA = "0x1BA89D8", Offset = "0x1BA49D8", Length = "0x8")]
		set;
	}
}
