using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000C6")]
public delegate void OnQueryFileListCompleteCallback(ref QueryFileListCallbackInfo data);
