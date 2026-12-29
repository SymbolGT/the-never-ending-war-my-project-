using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005C8")]
public enum EcomItemType
{
	[Token(Token = "0x400101E")]
	Durable,
	[Token(Token = "0x400101F")]
	Consumable,
	[Token(Token = "0x4001020")]
	Other
}
