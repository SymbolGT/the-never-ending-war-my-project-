using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000676")]
public struct SendRequestToJoinCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000690")]
	[field: Token(Token = "0x4001187")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6001B3C")]
		[Address(RVA = "0x1BAEC64", Offset = "0x1BAAC64", Length = "0x8")]
		get;
		[Token(Token = "0x6001B3D")]
		[Address(RVA = "0x1BAEC6C", Offset = "0x1BAAC6C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000691")]
	[field: Token(Token = "0x4001188")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6001B3E")]
		[Address(RVA = "0x1BAEC74", Offset = "0x1BAAC74", Length = "0x8")]
		get;
		[Token(Token = "0x6001B3F")]
		[Address(RVA = "0x1BAEC7C", Offset = "0x1BAAC7C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000692")]
	[field: Token(Token = "0x4001189")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001B40")]
		[Address(RVA = "0x1BAEC84", Offset = "0x1BAAC84", Length = "0x8")]
		get;
		[Token(Token = "0x6001B41")]
		[Address(RVA = "0x1BAEC8C", Offset = "0x1BAAC8C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000693")]
	[field: Token(Token = "0x400118A")]
	[field: FieldOffset(Offset = "0x18")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x6001B42")]
		[Address(RVA = "0x1BAEC94", Offset = "0x1BAAC94", Length = "0x8")]
		get;
		[Token(Token = "0x6001B43")]
		[Address(RVA = "0x1BAEC9C", Offset = "0x1BAAC9C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001B44")]
	[Address(RVA = "0x1BAECA4", Offset = "0x1BAACA4", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001B45")]
	[Address(RVA = "0x1BAECAC", Offset = "0x1BAACAC", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
