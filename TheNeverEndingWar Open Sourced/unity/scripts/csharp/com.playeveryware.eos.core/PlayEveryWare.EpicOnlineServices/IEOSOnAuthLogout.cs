using Cpp2ILInjected;
using Epic.OnlineServices.Auth;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000070")]
public interface IEOSOnAuthLogout
{
	[Token(Token = "0x6000221")]
	void OnAuthLogout(LogoutCallbackInfo logoutCallbackInfo);
}
