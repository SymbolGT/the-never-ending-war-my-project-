using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000714")]
public enum AntiCheatCommonClientActionReason
{
	[Token(Token = "0x40012EF")]
	Invalid,
	[Token(Token = "0x40012F0")]
	InternalError,
	[Token(Token = "0x40012F1")]
	InvalidMessage,
	[Token(Token = "0x40012F2")]
	AuthenticationFailed,
	[Token(Token = "0x40012F3")]
	NullClient,
	[Token(Token = "0x40012F4")]
	HeartbeatTimeout,
	[Token(Token = "0x40012F5")]
	ClientViolation,
	[Token(Token = "0x40012F6")]
	BackendViolation,
	[Token(Token = "0x40012F7")]
	TemporaryCooldown,
	[Token(Token = "0x40012F8")]
	TemporaryBanned,
	[Token(Token = "0x40012F9")]
	PermanentBanned
}
