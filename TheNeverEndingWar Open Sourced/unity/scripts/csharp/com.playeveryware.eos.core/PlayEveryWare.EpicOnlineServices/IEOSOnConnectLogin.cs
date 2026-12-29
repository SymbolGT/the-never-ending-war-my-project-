using Cpp2ILInjected;
using Epic.OnlineServices.Connect;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000071")]
public interface IEOSOnConnectLogin
{
	[Token(Token = "0x6000222")]
	void OnConnectLogin(LoginCallbackInfo loginCallbackInfo);
}
