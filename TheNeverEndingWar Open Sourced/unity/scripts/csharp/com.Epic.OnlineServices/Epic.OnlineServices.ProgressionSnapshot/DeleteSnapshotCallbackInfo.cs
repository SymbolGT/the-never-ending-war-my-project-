using Cpp2ILInjected;

namespace Epic.OnlineServices.ProgressionSnapshot;

[Token(Token = "0x2000302")]
public struct DeleteSnapshotCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170002FF")]
	[field: Token(Token = "0x40008DD")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000E2B")]
		[Address(RVA = "0x1B75CC0", Offset = "0x1B71CC0", Length = "0x8")]
		get;
		[Token(Token = "0x6000E2C")]
		[Address(RVA = "0x1B75CC8", Offset = "0x1B71CC8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000300")]
	[field: Token(Token = "0x40008DE")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000E2D")]
		[Address(RVA = "0x1B75CD0", Offset = "0x1B71CD0", Length = "0x8")]
		get;
		[Token(Token = "0x6000E2E")]
		[Address(RVA = "0x1B75CD8", Offset = "0x1B71CD8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000301")]
	[field: Token(Token = "0x40008DF")]
	[field: FieldOffset(Offset = "0x10")]
	public object ClientData
	{
		[Token(Token = "0x6000E2F")]
		[Address(RVA = "0x1B75CE0", Offset = "0x1B71CE0", Length = "0x8")]
		get;
		[Token(Token = "0x6000E30")]
		[Address(RVA = "0x1B75CE8", Offset = "0x1B71CE8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000E31")]
	[Address(RVA = "0x1B75CF0", Offset = "0x1B71CF0", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000E32")]
	[Address(RVA = "0x1B75CF8", Offset = "0x1B71CF8", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
