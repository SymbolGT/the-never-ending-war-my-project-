using Cpp2ILInjected;

namespace Epic.OnlineServices.Metrics;

[Token(Token = "0x20003C7")]
public struct EndPlayerSessionOptions
{
	[Token(Token = "0x170003D1")]
	[field: Token(Token = "0x4000AC9")]
	[field: FieldOffset(Offset = "0x0")]
	public EndPlayerSessionOptionsAccountId AccountId
	{
		[Token(Token = "0x6001128")]
		[Address(RVA = "0x1B83280", Offset = "0x1B7F280", Length = "0x14")]
		get;
		[Token(Token = "0x6001129")]
		[Address(RVA = "0x1B83294", Offset = "0x1B7F294", Length = "0x1C")]
		set;
	}
}
