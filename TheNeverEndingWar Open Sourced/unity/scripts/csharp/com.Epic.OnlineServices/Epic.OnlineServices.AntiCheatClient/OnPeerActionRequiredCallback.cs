using Cpp2ILInjected;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x200077A")]
public delegate void OnPeerActionRequiredCallback(ref OnClientActionRequiredCallbackInfo data);
