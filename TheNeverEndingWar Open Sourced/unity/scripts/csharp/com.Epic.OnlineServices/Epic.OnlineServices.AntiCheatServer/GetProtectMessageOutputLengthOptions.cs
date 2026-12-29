using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x20006FB")]
public struct GetProtectMessageOutputLengthOptions
{
	[Token(Token = "0x17000712")]
	[field: Token(Token = "0x40012B2")]
	[field: FieldOffset(Offset = "0x0")]
	public uint DataLengthBytes
	{
		[Token(Token = "0x6001D3E")]
		[Address(RVA = "0x1BB923C", Offset = "0x1BB523C", Length = "0x8")]
		get;
		[Token(Token = "0x6001D3F")]
		[Address(RVA = "0x1BB9244", Offset = "0x1BB5244", Length = "0x8")]
		set;
	}
}
