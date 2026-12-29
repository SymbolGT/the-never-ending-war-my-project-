using Cpp2ILInjected;

namespace Epic.OnlineServices;

[Token(Token = "0x2000020")]
public enum ComparisonOp
{
	[Token(Token = "0x400002E")]
	Equal,
	[Token(Token = "0x400002F")]
	Notequal,
	[Token(Token = "0x4000030")]
	Greaterthan,
	[Token(Token = "0x4000031")]
	Greaterthanorequal,
	[Token(Token = "0x4000032")]
	Lessthan,
	[Token(Token = "0x4000033")]
	Lessthanorequal,
	[Token(Token = "0x4000034")]
	Distance,
	[Token(Token = "0x4000035")]
	Anyof,
	[Token(Token = "0x4000036")]
	Notanyof,
	[Token(Token = "0x4000037")]
	Oneof,
	[Token(Token = "0x4000038")]
	Notoneof,
	[Token(Token = "0x4000039")]
	Contains,
	[Token(Token = "0x400003A")]
	Regexmatch,
	[Token(Token = "0x400003B")]
	Size
}
