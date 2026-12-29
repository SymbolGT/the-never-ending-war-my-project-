using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000499")]
public delegate void OnLeaveLobbyCallback(ref LeaveLobbyCallbackInfo data);
