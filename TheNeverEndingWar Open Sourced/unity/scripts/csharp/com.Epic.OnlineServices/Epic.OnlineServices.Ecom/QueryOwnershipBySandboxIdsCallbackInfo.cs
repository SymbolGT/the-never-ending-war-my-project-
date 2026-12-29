using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000608")]
public struct QueryOwnershipBySandboxIdsCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700061E")]
	[field: Token(Token = "0x400109A")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6001994")]
		[Address(RVA = "0x1BA7CC8", Offset = "0x1BA3CC8", Length = "0x8")]
		get;
		[Token(Token = "0x6001995")]
		[Address(RVA = "0x1BA7CD0", Offset = "0x1BA3CD0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700061F")]
	[field: Token(Token = "0x400109B")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6001996")]
		[Address(RVA = "0x1BA7CD8", Offset = "0x1BA3CD8", Length = "0x8")]
		get;
		[Token(Token = "0x6001997")]
		[Address(RVA = "0x1BA7CE0", Offset = "0x1BA3CE0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000620")]
	[field: Token(Token = "0x400109C")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001998")]
		[Address(RVA = "0x1BA7CE8", Offset = "0x1BA3CE8", Length = "0x8")]
		get;
		[Token(Token = "0x6001999")]
		[Address(RVA = "0x1BA7CF0", Offset = "0x1BA3CF0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000621")]
	[field: Token(Token = "0x400109D")]
	[field: FieldOffset(Offset = "0x18")]
	public SandboxIdItemOwnership[] SandboxIdItemOwnerships
	{
		[Token(Token = "0x600199A")]
		[Address(RVA = "0x1BA7CF8", Offset = "0x1BA3CF8", Length = "0x8")]
		get;
		[Token(Token = "0x600199B")]
		[Address(RVA = "0x1BA7D00", Offset = "0x1BA3D00", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600199C")]
	[Address(RVA = "0x1BA7D08", Offset = "0x1BA3D08", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x600199D")]
	[Address(RVA = "0x1BA7D10", Offset = "0x1BA3D10", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
