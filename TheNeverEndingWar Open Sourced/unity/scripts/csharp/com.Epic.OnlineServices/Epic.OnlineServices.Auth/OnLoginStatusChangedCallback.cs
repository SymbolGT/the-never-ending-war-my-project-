using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007ED")]
public delegate void OnLoginStatusChangedCallback(ref LoginStatusChangedCallbackInfo data);
