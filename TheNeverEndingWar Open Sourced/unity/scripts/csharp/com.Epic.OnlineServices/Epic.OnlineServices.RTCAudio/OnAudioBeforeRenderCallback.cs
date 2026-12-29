using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000235")]
public delegate void OnAudioBeforeRenderCallback(ref AudioBeforeRenderCallbackInfo data);
