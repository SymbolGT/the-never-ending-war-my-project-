using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000CC")]
public delegate ReadResult OnReadFileDataCallback(ref ReadFileDataCallbackInfo data);
