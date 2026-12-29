using Cpp2ILInjected;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x200077D")]
public delegate void OnPeerAuthStatusChangedCallback(ref OnClientAuthStatusChangedCallbackInfo data);
