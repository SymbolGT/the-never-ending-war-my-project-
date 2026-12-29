using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007F3")]
public delegate void OnQueryIdTokenCallback(ref QueryIdTokenCallbackInfo data);
