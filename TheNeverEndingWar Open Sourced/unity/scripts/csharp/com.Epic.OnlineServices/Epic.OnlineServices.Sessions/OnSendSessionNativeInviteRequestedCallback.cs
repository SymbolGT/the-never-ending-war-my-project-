using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000151")]
public delegate void OnSendSessionNativeInviteRequestedCallback(ref SendSessionNativeInviteRequestedCallbackInfo data);
