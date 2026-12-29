using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200027C")]
public enum RTCAudioInputStatus
{
	[Token(Token = "0x4000726")]
	Idle,
	[Token(Token = "0x4000727")]
	Recording,
	[Token(Token = "0x4000728")]
	RecordingSilent,
	[Token(Token = "0x4000729")]
	RecordingDisconnected,
	[Token(Token = "0x400072A")]
	Failed
}
