using Epic.OnlineServices.Auth;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000CF")]
public static class LoginCredentialTypeExtensions
{
	[Token(Token = "0x6000565")]
	[Address(RVA = "0x1C54638", Offset = "0x1C50638", Length = "0x18")]
	public static bool IsDemoed(this LoginCredentialType loginCredentialType)
	{
		bool flag = loginCredentialType < (LoginCredentialType)8;
		object obj = !flag;
		object obj2 = 246 >> (int)loginCredentialType;
		object obj3 = ~obj;
		return (byte)(obj3 & obj2) != 0;
	}
}
