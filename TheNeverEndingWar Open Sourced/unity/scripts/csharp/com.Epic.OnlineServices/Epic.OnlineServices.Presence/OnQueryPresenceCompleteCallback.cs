using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x200032D")]
public delegate void OnQueryPresenceCompleteCallback(ref QueryPresenceCallbackInfo data);
