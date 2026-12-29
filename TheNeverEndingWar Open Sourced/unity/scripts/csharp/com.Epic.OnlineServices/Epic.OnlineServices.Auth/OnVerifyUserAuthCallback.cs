using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007F9")]
public delegate void OnVerifyUserAuthCallback(ref VerifyUserAuthCallbackInfo data);
