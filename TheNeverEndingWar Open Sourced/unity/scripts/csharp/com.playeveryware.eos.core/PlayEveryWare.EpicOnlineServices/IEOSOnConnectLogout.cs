using Cpp2ILInjected;
using Epic.OnlineServices.Connect;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000072")]
public interface IEOSOnConnectLogout
{
	[Token(Token = "0x6000223")]
	void OnConnectLogout(LogoutCallbackInfo logoutCallbackInfo);
}
