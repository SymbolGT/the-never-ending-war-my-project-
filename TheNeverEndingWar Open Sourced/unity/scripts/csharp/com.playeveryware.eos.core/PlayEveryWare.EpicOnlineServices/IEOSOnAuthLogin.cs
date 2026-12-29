using Cpp2ILInjected;
using Epic.OnlineServices.Auth;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x200006F")]
public interface IEOSOnAuthLogin
{
	[Token(Token = "0x6000220")]
	void OnAuthLogin(LoginCallbackInfo loginCallbackInfo);
}
