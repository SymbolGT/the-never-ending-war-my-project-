using Cpp2ILInjected;

namespace Epic.OnlineServices;

[Token(Token = "0x200001D")]
public enum AttributeType
{
	[Token(Token = "0x4000023")]
	Boolean,
	[Token(Token = "0x4000024")]
	Int64,
	[Token(Token = "0x4000025")]
	Double,
	[Token(Token = "0x4000026")]
	String
}
