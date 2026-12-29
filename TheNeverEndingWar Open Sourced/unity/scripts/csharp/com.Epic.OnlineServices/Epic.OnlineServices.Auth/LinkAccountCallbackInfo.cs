using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007D0")]
public struct LinkAccountCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000807")]
	[field: Token(Token = "0x40015C8")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6002082")]
		[Address(RVA = "0x1BC4804", Offset = "0x1BC0804", Length = "0x8")]
		get;
		[Token(Token = "0x6002083")]
		[Address(RVA = "0x1BC480C", Offset = "0x1BC080C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000808")]
	[field: Token(Token = "0x40015C9")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6002084")]
		[Address(RVA = "0x1BC4814", Offset = "0x1BC0814", Length = "0x8")]
		get;
		[Token(Token = "0x6002085")]
		[Address(RVA = "0x1BC481C", Offset = "0x1BC081C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000809")]
	[field: Token(Token = "0x40015CA")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6002086")]
		[Address(RVA = "0x1BC4824", Offset = "0x1BC0824", Length = "0x8")]
		get;
		[Token(Token = "0x6002087")]
		[Address(RVA = "0x1BC482C", Offset = "0x1BC082C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700080A")]
	[field: Token(Token = "0x40015CB")]
	[field: FieldOffset(Offset = "0x18")]
	public PinGrantInfo? PinGrantInfo
	{
		[Token(Token = "0x6002088")]
		[Address(RVA = "0x1BC4834", Offset = "0x1BC0834", Length = "0x18")]
		get;
		[Token(Token = "0x6002089")]
		[Address(RVA = "0x1BC484C", Offset = "0x1BC084C", Length = "0x28")]
		set;
	}

	[Token(Token = "0x1700080B")]
	[field: Token(Token = "0x40015CC")]
	[field: FieldOffset(Offset = "0x40")]
	public EpicAccountId SelectedAccountId_DEPRECATED
	{
		[Token(Token = "0x600208A")]
		[Address(RVA = "0x1BC4874", Offset = "0x1BC0874", Length = "0x8")]
		get;
		[Token(Token = "0x600208B")]
		[Address(RVA = "0x1BC487C", Offset = "0x1BC087C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600208C")]
	[Address(RVA = "0x1BC4884", Offset = "0x1BC0884", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x600208D")]
	[Address(RVA = "0x1BC488C", Offset = "0x1BC088C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
