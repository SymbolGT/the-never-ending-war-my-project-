using Cpp2ILInjected;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x2000703")]
public delegate void OnMessageToClientCallback(ref OnMessageToClientCallbackInfo data);
