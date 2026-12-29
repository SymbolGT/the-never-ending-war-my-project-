using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000154")]
public delegate void OnSessionInviteAcceptedCallback(ref SessionInviteAcceptedCallbackInfo data);
