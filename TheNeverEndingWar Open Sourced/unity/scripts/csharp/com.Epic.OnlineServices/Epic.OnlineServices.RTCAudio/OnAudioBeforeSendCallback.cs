using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000238")]
public delegate void OnAudioBeforeSendCallback(ref AudioBeforeSendCallbackInfo data);
