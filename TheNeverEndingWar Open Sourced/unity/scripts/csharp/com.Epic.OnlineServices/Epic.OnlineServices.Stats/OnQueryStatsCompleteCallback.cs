using Cpp2ILInjected;

namespace Epic.OnlineServices.Stats;

[Token(Token = "0x20000EF")]
public delegate void OnQueryStatsCompleteCallback(ref OnQueryStatsCompleteCallbackInfo data);
