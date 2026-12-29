using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000160")]
public delegate void OnUnregisterPlayersCallback(ref UnregisterPlayersCallbackInfo data);
