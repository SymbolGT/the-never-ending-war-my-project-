using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200089E")]
public struct SetPortRangeOptions
{
	[Token(Token = "0x17000904")]
	[field: Token(Token = "0x400181E")]
	[field: FieldOffset(Offset = "0x0")]
	public ushort Port
	{
		[Token(Token = "0x60023CA")]
		[Address(RVA = "0x1BD222C", Offset = "0x1BCE22C", Length = "0x8")]
		get;
		[Token(Token = "0x60023CB")]
		[Address(RVA = "0x1BD2234", Offset = "0x1BCE234", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000905")]
	[field: Token(Token = "0x400181F")]
	[field: FieldOffset(Offset = "0x2")]
	public ushort MaxAdditionalPortsToTry
	{
		[Token(Token = "0x60023CC")]
		[Address(RVA = "0x1BD223C", Offset = "0x1BCE23C", Length = "0x8")]
		get;
		[Token(Token = "0x60023CD")]
		[Address(RVA = "0x1BD2244", Offset = "0x1BCE244", Length = "0x8")]
		set;
	}
}
