using Cpp2ILInjected;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x20006FD")]
public delegate void OnClientActionRequiredCallback(ref OnClientActionRequiredCallbackInfo data);
