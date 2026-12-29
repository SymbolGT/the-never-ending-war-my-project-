using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x200060C")]
public struct QueryOwnershipCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000625")]
	[field: Token(Token = "0x40010A9")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x60019A6")]
		[Address(RVA = "0x1BA7ECC", Offset = "0x1BA3ECC", Length = "0x8")]
		get;
		[Token(Token = "0x60019A7")]
		[Address(RVA = "0x1BA7ED4", Offset = "0x1BA3ED4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000626")]
	[field: Token(Token = "0x40010AA")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x60019A8")]
		[Address(RVA = "0x1BA7EDC", Offset = "0x1BA3EDC", Length = "0x8")]
		get;
		[Token(Token = "0x60019A9")]
		[Address(RVA = "0x1BA7EE4", Offset = "0x1BA3EE4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000627")]
	[field: Token(Token = "0x40010AB")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60019AA")]
		[Address(RVA = "0x1BA7EEC", Offset = "0x1BA3EEC", Length = "0x8")]
		get;
		[Token(Token = "0x60019AB")]
		[Address(RVA = "0x1BA7EF4", Offset = "0x1BA3EF4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000628")]
	[field: Token(Token = "0x40010AC")]
	[field: FieldOffset(Offset = "0x18")]
	public ItemOwnership[] ItemOwnership
	{
		[Token(Token = "0x60019AC")]
		[Address(RVA = "0x1BA7EFC", Offset = "0x1BA3EFC", Length = "0x8")]
		get;
		[Token(Token = "0x60019AD")]
		[Address(RVA = "0x1BA7F04", Offset = "0x1BA3F04", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60019AE")]
	[Address(RVA = "0x1BA7F0C", Offset = "0x1BA3F0C", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60019AF")]
	[Address(RVA = "0x1BA7F14", Offset = "0x1BA3F14", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
