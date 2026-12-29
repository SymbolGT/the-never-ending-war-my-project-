using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000327")]
public delegate void OnJoinGameAcceptedCallback(ref JoinGameAcceptedCallbackInfo data);
