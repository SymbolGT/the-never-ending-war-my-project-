using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000136")]
public delegate void OnDestroySessionCallback(ref DestroySessionCallbackInfo data);
