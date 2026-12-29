using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200023B")]
public delegate void OnAudioDevicesChangedCallback(ref AudioDevicesChangedCallbackInfo data);
