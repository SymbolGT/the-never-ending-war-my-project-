using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000397")]
public enum ReadResult
{
	[Token(Token = "0x4000A3B")]
	ContinueReading = 1,
	[Token(Token = "0x4000A3C")]
	FailRequest,
	[Token(Token = "0x4000A3D")]
	CancelRequest
}
