using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000767")]
public struct GetProtectMessageOutputLengthOptions
{
	[Token(Token = "0x1700078C")]
	[field: Token(Token = "0x400146C")]
	[field: FieldOffset(Offset = "0x0")]
	public uint DataLengthBytes
	{
		[Token(Token = "0x6001EC0")]
		[Address(RVA = "0x1BBD8A4", Offset = "0x1BB98A4", Length = "0x8")]
		get;
		[Token(Token = "0x6001EC1")]
		[Address(RVA = "0x1BBD8AC", Offset = "0x1BB98AC", Length = "0x8")]
		set;
	}
}
