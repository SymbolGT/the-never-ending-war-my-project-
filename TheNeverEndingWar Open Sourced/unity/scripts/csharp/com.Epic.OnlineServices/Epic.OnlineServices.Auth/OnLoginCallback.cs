using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007EA")]
public delegate void OnLoginCallback(ref LoginCallbackInfo data);
