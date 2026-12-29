using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200015D")]
public delegate void OnStartSessionCallback(ref StartSessionCallbackInfo data);
