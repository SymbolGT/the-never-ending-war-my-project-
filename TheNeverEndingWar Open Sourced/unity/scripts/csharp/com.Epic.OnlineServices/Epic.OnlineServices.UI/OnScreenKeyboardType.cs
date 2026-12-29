using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000083")]
public enum OnScreenKeyboardType
{
	[Token(Token = "0x40002B6")]
	None,
	[Token(Token = "0x40002B7")]
	Default,
	[Token(Token = "0x40002B8")]
	Text,
	[Token(Token = "0x40002B9")]
	TelephoneNumber,
	[Token(Token = "0x40002BA")]
	Url,
	[Token(Token = "0x40002BB")]
	Email,
	[Token(Token = "0x40002BC")]
	Numeric,
	[Token(Token = "0x40002BD")]
	Decimal,
	[Token(Token = "0x40002BE")]
	Search
}
