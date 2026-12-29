using Cpp2ILInjected;

namespace Epic.OnlineServices.Stats;

[Token(Token = "0x20000EC")]
public delegate void OnIngestStatCompleteCallback(ref IngestStatCompleteCallbackInfo data);
