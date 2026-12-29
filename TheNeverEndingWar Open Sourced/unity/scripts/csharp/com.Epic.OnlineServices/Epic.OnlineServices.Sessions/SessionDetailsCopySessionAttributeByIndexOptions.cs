using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000180")]
public struct SessionDetailsCopySessionAttributeByIndexOptions
{
	[Token(Token = "0x17000154")]
	[field: Token(Token = "0x40004DF")]
	[field: FieldOffset(Offset = "0x0")]
	public uint AttrIndex
	{
		[Token(Token = "0x6000833")]
		[Address(RVA = "0x1B5BAC0", Offset = "0x1B57AC0", Length = "0x8")]
		get;
		[Token(Token = "0x6000834")]
		[Address(RVA = "0x1B5BAC8", Offset = "0x1B57AC8", Length = "0x8")]
		set;
	}
}
