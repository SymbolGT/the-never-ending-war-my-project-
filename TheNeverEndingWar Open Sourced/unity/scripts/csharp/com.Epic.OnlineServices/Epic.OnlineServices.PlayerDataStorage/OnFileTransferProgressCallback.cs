using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000372")]
public delegate void OnFileTransferProgressCallback(ref FileTransferProgressCallbackInfo data);
