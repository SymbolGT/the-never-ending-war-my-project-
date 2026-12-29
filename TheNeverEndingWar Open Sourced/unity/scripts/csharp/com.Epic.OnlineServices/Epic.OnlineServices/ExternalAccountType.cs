using Cpp2ILInjected;

namespace Epic.OnlineServices;

[Token(Token = "0x2000023")]
public enum ExternalAccountType
{
	[Token(Token = "0x400003D")]
	Epic,
	[Token(Token = "0x400003E")]
	Steam,
	[Token(Token = "0x400003F")]
	Psn,
	[Token(Token = "0x4000040")]
	Xbl,
	[Token(Token = "0x4000041")]
	Discord,
	[Token(Token = "0x4000042")]
	Gog,
	[Token(Token = "0x4000043")]
	Nintendo,
	[Token(Token = "0x4000044")]
	Uplay,
	[Token(Token = "0x4000045")]
	Openid,
	[Token(Token = "0x4000046")]
	Apple,
	[Token(Token = "0x4000047")]
	Google,
	[Token(Token = "0x4000048")]
	Oculus,
	[Token(Token = "0x4000049")]
	Itchio,
	[Token(Token = "0x400004A")]
	Amazon
}
