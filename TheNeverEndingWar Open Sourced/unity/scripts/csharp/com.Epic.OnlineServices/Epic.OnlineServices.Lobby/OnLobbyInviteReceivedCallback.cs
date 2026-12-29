using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004A5")]
public delegate void OnLobbyInviteReceivedCallback(ref LobbyInviteReceivedCallbackInfo data);
