using Cpp2ILInjected;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x2000700")]
public delegate void OnClientAuthStatusChangedCallback(ref OnClientAuthStatusChangedCallbackInfo data);
