using Cpp2ILInjected;

namespace Epic.OnlineServices;

[Token(Token = "0x2000024")]
public enum ExternalCredentialType
{
	[Token(Token = "0x400004C")]
	Epic,
	[Token(Token = "0x400004D")]
	SteamAppTicket,
	[Token(Token = "0x400004E")]
	PsnIdToken,
	[Token(Token = "0x400004F")]
	XblXstsToken,
	[Token(Token = "0x4000050")]
	DiscordAccessToken,
	[Token(Token = "0x4000051")]
	GogSessionTicket,
	[Token(Token = "0x4000052")]
	NintendoIdToken,
	[Token(Token = "0x4000053")]
	NintendoNsaIdToken,
	[Token(Token = "0x4000054")]
	UplayAccessToken,
	[Token(Token = "0x4000055")]
	OpenidAccessToken,
	[Token(Token = "0x4000056")]
	DeviceidAccessToken,
	[Token(Token = "0x4000057")]
	AppleIdToken,
	[Token(Token = "0x4000058")]
	GoogleIdToken,
	[Token(Token = "0x4000059")]
	OculusUseridNonce,
	[Token(Token = "0x400005A")]
	ItchioJwt,
	[Token(Token = "0x400005B")]
	ItchioKey,
	[Token(Token = "0x400005C")]
	EpicIdToken,
	[Token(Token = "0x400005D")]
	AmazonAccessToken,
	[Token(Token = "0x400005E")]
	SteamSessionTicket
}
