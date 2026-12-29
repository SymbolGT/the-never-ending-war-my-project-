using Cpp2ILInjected;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003BF")]
public struct UpdateModCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170003C2")]
	[field: Token(Token = "0x4000AAB")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6001100")]
		[Address(RVA = "0x1B82B54", Offset = "0x1B7EB54", Length = "0x8")]
		get;
		[Token(Token = "0x6001101")]
		[Address(RVA = "0x1B82B5C", Offset = "0x1B7EB5C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003C3")]
	[field: Token(Token = "0x4000AAC")]
	[field: FieldOffset(Offset = "0x8")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001102")]
		[Address(RVA = "0x1B82B64", Offset = "0x1B7EB64", Length = "0x8")]
		get;
		[Token(Token = "0x6001103")]
		[Address(RVA = "0x1B82B6C", Offset = "0x1B7EB6C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003C4")]
	[field: Token(Token = "0x4000AAD")]
	[field: FieldOffset(Offset = "0x10")]
	public object ClientData
	{
		[Token(Token = "0x6001104")]
		[Address(RVA = "0x1B82B74", Offset = "0x1B7EB74", Length = "0x8")]
		get;
		[Token(Token = "0x6001105")]
		[Address(RVA = "0x1B82B7C", Offset = "0x1B7EB7C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003C5")]
	[field: Token(Token = "0x4000AAE")]
	[field: FieldOffset(Offset = "0x18")]
	public ModIdentifier? Mod
	{
		[Token(Token = "0x6001106")]
		[Address(RVA = "0x1B82B84", Offset = "0x1B7EB84", Length = "0x18")]
		get;
		[Token(Token = "0x6001107")]
		[Address(RVA = "0x1B82B9C", Offset = "0x1B7EB9C", Length = "0x28")]
		set;
	}

	[Token(Token = "0x6001108")]
	[Address(RVA = "0x1B82BC4", Offset = "0x1B7EBC4", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6001109")]
	[Address(RVA = "0x1B82BCC", Offset = "0x1B7EBCC", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
