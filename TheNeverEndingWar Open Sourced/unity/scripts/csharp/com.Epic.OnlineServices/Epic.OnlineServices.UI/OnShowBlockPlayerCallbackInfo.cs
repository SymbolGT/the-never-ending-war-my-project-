using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000087")]
public struct OnShowBlockPlayerCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x17000065")]
	[field: Token(Token = "0x40002C0")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x600049D")]
		[Address(RVA = "0x1B4C5D0", Offset = "0x1B485D0", Length = "0x8")]
		get;
		[Token(Token = "0x600049E")]
		[Address(RVA = "0x1B4C5D8", Offset = "0x1B485D8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000066")]
	[field: Token(Token = "0x40002C1")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x600049F")]
		[Address(RVA = "0x1B4C5E0", Offset = "0x1B485E0", Length = "0x8")]
		get;
		[Token(Token = "0x60004A0")]
		[Address(RVA = "0x1B4C5E8", Offset = "0x1B485E8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000067")]
	[field: Token(Token = "0x40002C2")]
	[field: FieldOffset(Offset = "0x10")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60004A1")]
		[Address(RVA = "0x1B4C5F0", Offset = "0x1B485F0", Length = "0x8")]
		get;
		[Token(Token = "0x60004A2")]
		[Address(RVA = "0x1B4C5F8", Offset = "0x1B485F8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000068")]
	[field: Token(Token = "0x40002C3")]
	[field: FieldOffset(Offset = "0x18")]
	public EpicAccountId TargetUserId
	{
		[Token(Token = "0x60004A3")]
		[Address(RVA = "0x1B4C600", Offset = "0x1B48600", Length = "0x8")]
		get;
		[Token(Token = "0x60004A4")]
		[Address(RVA = "0x1B4C608", Offset = "0x1B48608", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60004A5")]
	[Address(RVA = "0x1B4C610", Offset = "0x1B48610", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x60004A6")]
	[Address(RVA = "0x1B4C618", Offset = "0x1B48618", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
