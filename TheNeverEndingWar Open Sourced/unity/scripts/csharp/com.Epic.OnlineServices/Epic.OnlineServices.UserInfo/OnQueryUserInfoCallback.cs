using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000043")]
public delegate void OnQueryUserInfoCallback(ref QueryUserInfoCallbackInfo data);
