using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007D7")]
public enum LoginCredentialType
{
	[Token(Token = "0x40015EB")]
	PasswordDeprecated,
	[Token(Token = "0x40015EC")]
	ExchangeCode,
	[Token(Token = "0x40015ED")]
	PersistentAuth,
	[Token(Token = "0x40015EE")]
	DeviceCode,
	[Token(Token = "0x40015EF")]
	Developer,
	[Token(Token = "0x40015F0")]
	RefreshToken,
	[Token(Token = "0x40015F1")]
	AccountPortal,
	[Token(Token = "0x40015F2")]
	ExternalAuth
}
