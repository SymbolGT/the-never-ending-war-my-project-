using Cpp2ILInjected;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x2000557")]
public enum IntegratedPlatformPreLogoutAction
{
	[Token(Token = "0x4000E8F")]
	ProcessLogoutImmediately,
	[Token(Token = "0x4000E90")]
	DeferLogout
}
