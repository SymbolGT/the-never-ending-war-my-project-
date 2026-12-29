using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003EC")]
public struct AttributeData
{
	[Token(Token = "0x170003DD")]
	[field: Token(Token = "0x4000B21")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String Key
	{
		[Token(Token = "0x600116B")]
		[Address(RVA = "0x1B84128", Offset = "0x1B80128", Length = "0x8")]
		get;
		[Token(Token = "0x600116C")]
		[Address(RVA = "0x1B84130", Offset = "0x1B80130", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003DE")]
	[field: Token(Token = "0x4000B22")]
	[field: FieldOffset(Offset = "0x8")]
	public AttributeDataValue Value
	{
		[Token(Token = "0x600116D")]
		[Address(RVA = "0x1B84138", Offset = "0x1B80138", Length = "0x20")]
		get;
		[Token(Token = "0x600116E")]
		[Address(RVA = "0x1B84158", Offset = "0x1B80158", Length = "0x30")]
		set;
	}
}
