using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007E7")]
public delegate void OnLinkAccountCallback(ref LinkAccountCallbackInfo data);
