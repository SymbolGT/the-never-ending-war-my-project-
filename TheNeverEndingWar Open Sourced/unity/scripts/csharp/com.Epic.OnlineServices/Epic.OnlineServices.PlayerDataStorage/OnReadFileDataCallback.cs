using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200037E")]
public delegate ReadResult OnReadFileDataCallback(ref ReadFileDataCallbackInfo data);
