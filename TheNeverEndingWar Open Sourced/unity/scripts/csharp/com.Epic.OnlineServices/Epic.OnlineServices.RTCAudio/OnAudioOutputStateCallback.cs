using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000241")]
public delegate void OnAudioOutputStateCallback(ref AudioOutputStateCallbackInfo data);
