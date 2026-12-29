using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000381")]
public delegate void OnWriteFileCompleteCallback(ref WriteFileCallbackInfo data);
