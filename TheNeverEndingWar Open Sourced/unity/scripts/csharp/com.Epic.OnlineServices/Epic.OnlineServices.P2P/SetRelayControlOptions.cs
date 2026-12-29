using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x20008A0")]
public struct SetRelayControlOptions
{
	[Token(Token = "0x17000906")]
	[field: Token(Token = "0x4001823")]
	[field: FieldOffset(Offset = "0x0")]
	public RelayControl RelayControl
	{
		[Token(Token = "0x60023D0")]
		[Address(RVA = "0x1BD2250", Offset = "0x1BCE250", Length = "0x8")]
		get;
		[Token(Token = "0x60023D1")]
		[Address(RVA = "0x1BD2258", Offset = "0x1BCE258", Length = "0x8")]
		set;
	}
}
