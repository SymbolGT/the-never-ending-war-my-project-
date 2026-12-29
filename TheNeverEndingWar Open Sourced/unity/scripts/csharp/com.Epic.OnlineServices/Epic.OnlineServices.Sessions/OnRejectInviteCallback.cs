using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200014B")]
public delegate void OnRejectInviteCallback(ref RejectInviteCallbackInfo data);
