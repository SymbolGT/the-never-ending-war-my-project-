using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000163")]
public delegate void OnUpdateSessionCallback(ref UpdateSessionCallbackInfo data);
