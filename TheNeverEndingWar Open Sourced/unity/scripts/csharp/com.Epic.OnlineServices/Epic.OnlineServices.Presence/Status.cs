using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000352")]
public enum Status
{
	[Token(Token = "0x400099B")]
	Offline,
	[Token(Token = "0x400099C")]
	Online,
	[Token(Token = "0x400099D")]
	Away,
	[Token(Token = "0x400099E")]
	ExtendedAway,
	[Token(Token = "0x400099F")]
	DoNotDisturb
}
