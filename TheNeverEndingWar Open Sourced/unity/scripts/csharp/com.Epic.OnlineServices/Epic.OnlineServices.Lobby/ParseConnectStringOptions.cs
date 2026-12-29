using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004C9")]
public struct ParseConnectStringOptions
{
	[Token(Token = "0x170004B5")]
	[field: Token(Token = "0x4000D2B")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String ConnectString
	{
		[Token(Token = "0x60014C6")]
		[Address(RVA = "0x1B947FC", Offset = "0x1B907FC", Length = "0x8")]
		get;
		[Token(Token = "0x60014C7")]
		[Address(RVA = "0x1B94804", Offset = "0x1B90804", Length = "0x8")]
		set;
	}
}
