using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007F6")]
public delegate void OnVerifyIdTokenCallback(ref VerifyIdTokenCallbackInfo data);
