using Cpp2ILInjected;

namespace Epic.OnlineServices.Platform;

[Token(Token = "0x20007A1")]
public enum DesktopCrossplayStatus
{
	[Token(Token = "0x4001507")]
	Ok,
	[Token(Token = "0x4001508")]
	ApplicationNotBootstrapped,
	[Token(Token = "0x4001509")]
	ServiceNotInstalled,
	[Token(Token = "0x400150A")]
	ServiceStartFailed,
	[Token(Token = "0x400150B")]
	ServiceNotRunning,
	[Token(Token = "0x400150C")]
	OverlayDisabled,
	[Token(Token = "0x400150D")]
	OverlayNotInstalled,
	[Token(Token = "0x400150E")]
	OverlayTrustCheckFailed,
	[Token(Token = "0x400150F")]
	OverlayLoadFailed
}
