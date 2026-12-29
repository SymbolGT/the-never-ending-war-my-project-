using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000040")]
public delegate void OnQueryUserInfoByExternalAccountCallback(ref QueryUserInfoByExternalAccountCallbackInfo data);
