using Cpp2ILInjected;
using Epic.OnlineServices.Auth;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000CF")]
public static class LoginCredentialTypeExtensions
{
	[Token(Token = "0x6000565")]
	[Address(RVA = "0x1C54638", Offset = "0x1C50638", Length = "0x18")]
	public static bool IsDemoed(this LoginCredentialType loginCredentialType)
	{
		return false;
	}
}
