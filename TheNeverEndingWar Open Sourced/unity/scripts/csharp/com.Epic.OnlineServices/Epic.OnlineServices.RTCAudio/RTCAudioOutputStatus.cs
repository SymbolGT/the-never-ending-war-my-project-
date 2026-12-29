using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200027E")]
public enum RTCAudioOutputStatus
{
	[Token(Token = "0x400074F")]
	Idle,
	[Token(Token = "0x4000750")]
	Playing,
	[Token(Token = "0x4000751")]
	Failed
}
