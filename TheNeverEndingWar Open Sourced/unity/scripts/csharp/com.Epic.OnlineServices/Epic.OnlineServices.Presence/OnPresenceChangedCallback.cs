using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x200032A")]
public delegate void OnPresenceChangedCallback(ref PresenceChangedCallbackInfo data);
