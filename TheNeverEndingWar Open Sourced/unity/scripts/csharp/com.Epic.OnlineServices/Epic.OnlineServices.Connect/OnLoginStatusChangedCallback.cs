using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006C5")]
public delegate void OnLoginStatusChangedCallback(ref LoginStatusChangedCallbackInfo data);
