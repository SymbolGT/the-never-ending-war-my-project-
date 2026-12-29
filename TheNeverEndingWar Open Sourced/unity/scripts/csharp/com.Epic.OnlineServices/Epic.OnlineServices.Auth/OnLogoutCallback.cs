using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007F0")]
public delegate void OnLogoutCallback(ref LogoutCallbackInfo data);
