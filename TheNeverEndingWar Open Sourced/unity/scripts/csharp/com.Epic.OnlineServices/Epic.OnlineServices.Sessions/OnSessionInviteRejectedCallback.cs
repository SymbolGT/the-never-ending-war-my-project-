using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200015A")]
public delegate void OnSessionInviteRejectedCallback(ref SessionInviteRejectedCallbackInfo data);
