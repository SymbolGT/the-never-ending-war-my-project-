using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200013F")]
public delegate void OnJoinSessionCallback(ref JoinSessionCallbackInfo data);
