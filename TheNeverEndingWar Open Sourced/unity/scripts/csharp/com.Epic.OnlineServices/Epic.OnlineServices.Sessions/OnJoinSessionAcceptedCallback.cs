using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200013C")]
public delegate void OnJoinSessionAcceptedCallback(ref JoinSessionAcceptedCallbackInfo data);
