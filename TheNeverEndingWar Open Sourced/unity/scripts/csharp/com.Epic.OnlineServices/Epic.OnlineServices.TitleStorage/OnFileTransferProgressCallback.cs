using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000C0")]
public delegate void OnFileTransferProgressCallback(ref FileTransferProgressCallbackInfo data);
