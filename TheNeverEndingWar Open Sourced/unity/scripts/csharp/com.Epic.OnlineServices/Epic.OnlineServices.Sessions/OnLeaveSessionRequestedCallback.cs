using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000142")]
public delegate void OnLeaveSessionRequestedCallback(ref LeaveSessionRequestedCallbackInfo data);
