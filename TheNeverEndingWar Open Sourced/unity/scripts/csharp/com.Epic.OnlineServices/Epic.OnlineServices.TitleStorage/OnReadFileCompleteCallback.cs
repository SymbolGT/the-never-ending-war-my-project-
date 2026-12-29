using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000C9")]
public delegate void OnReadFileCompleteCallback(ref ReadFileCallbackInfo data);
