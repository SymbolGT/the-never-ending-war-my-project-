using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000C3")]
public delegate void OnQueryFileCompleteCallback(ref QueryFileCallbackInfo data);
