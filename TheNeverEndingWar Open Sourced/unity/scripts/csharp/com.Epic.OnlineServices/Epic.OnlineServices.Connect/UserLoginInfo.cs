using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006EA")]
public struct UserLoginInfo
{
	[Token(Token = "0x170006FE")]
	[field: Token(Token = "0x4001276")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String DisplayName
	{
		[Token(Token = "0x6001CE8")]
		[Address(RVA = "0x1BB6AD8", Offset = "0x1BB2AD8", Length = "0x8")]
		get;
		[Token(Token = "0x6001CE9")]
		[Address(RVA = "0x1BB6AE0", Offset = "0x1BB2AE0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170006FF")]
	[field: Token(Token = "0x4001277")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String NsaIdToken
	{
		[Token(Token = "0x6001CEA")]
		[Address(RVA = "0x1BB6AE8", Offset = "0x1BB2AE8", Length = "0x8")]
		get;
		[Token(Token = "0x6001CEB")]
		[Address(RVA = "0x1BB6AF0", Offset = "0x1BB2AF0", Length = "0x8")]
		set;
	}
}
