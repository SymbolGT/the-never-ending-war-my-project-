using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000157")]
public delegate void OnSessionInviteReceivedCallback(ref SessionInviteReceivedCallbackInfo data);
