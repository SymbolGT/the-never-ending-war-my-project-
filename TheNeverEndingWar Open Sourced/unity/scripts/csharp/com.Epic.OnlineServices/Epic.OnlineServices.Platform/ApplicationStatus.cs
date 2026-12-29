using Cpp2ILInjected;

namespace Epic.OnlineServices.Platform;

[Token(Token = "0x200079E")]
public enum ApplicationStatus
{
	[Token(Token = "0x40014FE")]
	BackgroundConstrained,
	[Token(Token = "0x40014FF")]
	BackgroundUnconstrained,
	[Token(Token = "0x4001500")]
	BackgroundSuspended,
	[Token(Token = "0x4001501")]
	Foreground
}
