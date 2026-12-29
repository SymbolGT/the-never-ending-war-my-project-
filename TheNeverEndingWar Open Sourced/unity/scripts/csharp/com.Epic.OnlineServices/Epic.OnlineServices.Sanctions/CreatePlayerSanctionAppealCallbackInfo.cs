using Cpp2ILInjected;

namespace Epic.OnlineServices.Sanctions;

[Token(Token = "0x20001CD")]
public struct CreatePlayerSanctionAppealCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x1700019F")]
	[field: Token(Token = "0x40005C9")]
	[field: FieldOffset(Offset = "0x0")]
	public Result ResultCode
	{
		[Token(Token = "0x6000956")]
		[Address(RVA = "0x1B612A4", Offset = "0x1B5D2A4", Length = "0x8")]
		get;
		[Token(Token = "0x6000957")]
		[Address(RVA = "0x1B612AC", Offset = "0x1B5D2AC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001A0")]
	[field: Token(Token = "0x40005CA")]
	[field: FieldOffset(Offset = "0x8")]
	public object ClientData
	{
		[Token(Token = "0x6000958")]
		[Address(RVA = "0x1B612B4", Offset = "0x1B5D2B4", Length = "0x8")]
		get;
		[Token(Token = "0x6000959")]
		[Address(RVA = "0x1B612BC", Offset = "0x1B5D2BC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001A1")]
	[field: Token(Token = "0x40005CB")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String ReferenceId
	{
		[Token(Token = "0x600095A")]
		[Address(RVA = "0x1B612C4", Offset = "0x1B5D2C4", Length = "0x8")]
		get;
		[Token(Token = "0x600095B")]
		[Address(RVA = "0x1B612CC", Offset = "0x1B5D2CC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600095C")]
	[Address(RVA = "0x1B612D4", Offset = "0x1B5D2D4", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x600095D")]
	[Address(RVA = "0x1B612DC", Offset = "0x1B5D2DC", Length = "0x20")]
	public Result? GetResultCode()
	{
		return null;
	}
}
