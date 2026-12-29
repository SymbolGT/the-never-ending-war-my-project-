using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000139")]
public delegate void OnEndSessionCallback(ref EndSessionCallbackInfo data);
