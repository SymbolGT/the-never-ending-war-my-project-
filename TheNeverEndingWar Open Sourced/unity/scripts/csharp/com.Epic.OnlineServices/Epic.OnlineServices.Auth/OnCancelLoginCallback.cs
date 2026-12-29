using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007E1")]
public delegate void OnCancelLoginCallback(ref CancelLoginCallbackInfo data);
