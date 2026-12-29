using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000391")]
public struct ReadFileCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700037F")]
	[field: Token(Token = "0x4000A1A")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6001035")]
		[Address(RVA = "0x1B7FCC4", Offset = "0x1B7BCC4", Length = "0x8")]
		get;
		[Token(Token = "0x6001036")]
		[Address(RVA = "0x1B7FCCC", Offset = "0x1B7BCCC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000380")]
	[field: Token(Token = "0x4000A1B")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6001037")]
		[Address(RVA = "0x1B7FCD4", Offset = "0x1B7BCD4", Length = "0x8")]
		get;
		[Token(Token = "0x6001038")]
		[Address(RVA = "0x1B7FCDC", Offset = "0x1B7BCDC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000381")]
	[field: Token(Token = "0x4000A1C")]
	[field: FieldOffset(Offset = "0x10")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001039")]
		[Address(RVA = "0x1B7FCE4", Offset = "0x1B7BCE4", Length = "0x8")]
		get;
		[Token(Token = "0x600103A")]
		[Address(RVA = "0x1B7FCEC", Offset = "0x1B7BCEC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000382")]
	[field: Token(Token = "0x4000A1D")]
	[field: FieldOffset(Offset = "0x18")]
	public Utf8String Filename
	{
		[Token(Token = "0x600103B")]
		[Address(RVA = "0x1B7FCF4", Offset = "0x1B7BCF4", Length = "0x8")]
		get;
		[Token(Token = "0x600103C")]
		[Address(RVA = "0x1B7FCFC", Offset = "0x1B7BCFC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600103D")]
	[Address(RVA = "0x1B7FD04", Offset = "0x1B7BD04", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x600103E")]
	[Address(RVA = "0x1B7FD0C", Offset = "0x1B7BD0C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
