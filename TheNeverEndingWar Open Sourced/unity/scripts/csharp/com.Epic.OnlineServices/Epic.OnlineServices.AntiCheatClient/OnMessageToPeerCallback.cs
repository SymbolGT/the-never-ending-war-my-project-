using Cpp2ILInjected;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000772")]
public delegate void OnMessageToPeerCallback(ref OnMessageToClientCallbackInfo data);
