using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200027F")]
public enum RTCAudioStatus
{
	[Token(Token = "0x4000753")]
	Unsupported,
	[Token(Token = "0x4000754")]
	Enabled,
	[Token(Token = "0x4000755")]
	Disabled,
	[Token(Token = "0x4000756")]
	AdminDisabled,
	[Token(Token = "0x4000757")]
	NotListeningDisabled
}
