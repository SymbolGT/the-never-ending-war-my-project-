using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000600")]
public struct QueryEntitlementsCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000610")]
	[field: Token(Token = "0x400107F")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6001970")]
		[Address(RVA = "0x1BA792C", Offset = "0x1BA392C", Length = "0x8")]
		get;
		[Token(Token = "0x6001971")]
		[Address(RVA = "0x1BA7934", Offset = "0x1BA3934", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000611")]
	[field: Token(Token = "0x4001080")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6001972")]
		[Address(RVA = "0x1BA793C", Offset = "0x1BA393C", Length = "0x8")]
		get;
		[Token(Token = "0x6001973")]
		[Address(RVA = "0x1BA7944", Offset = "0x1BA3944", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000612")]
	[field: Token(Token = "0x4001081")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001974")]
		[Address(RVA = "0x1BA794C", Offset = "0x1BA394C", Length = "0x8")]
		get;
		[Token(Token = "0x6001975")]
		[Address(RVA = "0x1BA7954", Offset = "0x1BA3954", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6001976")]
	[Address(RVA = "0x1BA795C", Offset = "0x1BA395C", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001977")]
	[Address(RVA = "0x1BA7964", Offset = "0x1BA3964", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
