using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000B9")]
public struct FileTransferProgressCallbackInfo : ICallbackInfo
{
	[Token(Token = "0x170000A4")]
	[field: Token(Token = "0x4000359")]
	[field: FieldOffset(Offset = "0x0")]
	public object ClientData
	{
		[Token(Token = "0x6000577")]
		[Address(RVA = "0x1B4FB70", Offset = "0x1B4BB70", Length = "0x8")]
		get;
		[Token(Token = "0x6000578")]
		[Address(RVA = "0x1B4FB78", Offset = "0x1B4BB78", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170000A5")]
	[field: Token(Token = "0x400035A")]
	[field: FieldOffset(Offset = "0x8")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000579")]
		[Address(RVA = "0x1B4FB80", Offset = "0x1B4BB80", Length = "0x8")]
		get;
		[Token(Token = "0x600057A")]
		[Address(RVA = "0x1B4FB88", Offset = "0x1B4BB88", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170000A6")]
	[field: Token(Token = "0x400035B")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String Filename
	{
		[Token(Token = "0x600057B")]
		[Address(RVA = "0x1B4FB90", Offset = "0x1B4BB90", Length = "0x8")]
		get;
		[Token(Token = "0x600057C")]
		[Address(RVA = "0x1B4FB98", Offset = "0x1B4BB98", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170000A7")]
	[field: Token(Token = "0x400035C")]
	[field: FieldOffset(Offset = "0x18")]
	public uint BytesTransferred
	{
		[Token(Token = "0x600057D")]
		[Address(RVA = "0x1B4FBA0", Offset = "0x1B4BBA0", Length = "0x8")]
		get;
		[Token(Token = "0x600057E")]
		[Address(RVA = "0x1B4FBA8", Offset = "0x1B4BBA8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170000A8")]
	[field: Token(Token = "0x400035D")]
	[field: FieldOffset(Offset = "0x1C")]
	public uint TotalFileSizeBytes
	{
		[Token(Token = "0x600057F")]
		[Address(RVA = "0x1B4FBB0", Offset = "0x1B4BBB0", Length = "0x8")]
		get;
		[Token(Token = "0x6000580")]
		[Address(RVA = "0x1B4FBB8", Offset = "0x1B4BBB8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000581")]
	[Address(RVA = "0x1B4FBC0", Offset = "0x1B4BBC0", Length = "0x8")]
	public object GetClientData()
	{
		return null;
	}

	[Token(Token = "0x6000582")]
	[Address(RVA = "0x1B4FBC8", Offset = "0x1B4BBC8", Length = "0x8")]
	public Result? GetResultCode()
	{
		return null;
	}
}
