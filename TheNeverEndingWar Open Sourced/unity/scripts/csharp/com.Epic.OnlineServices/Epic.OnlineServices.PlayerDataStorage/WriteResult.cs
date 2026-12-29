using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200039E")]
public enum WriteResult
{
	[Token(Token = "0x4000A5A")]
	ContinueWriting = 1,
	[Token(Token = "0x4000A5B")]
	CompleteRequest,
	[Token(Token = "0x4000A5C")]
	FailRequest,
	[Token(Token = "0x4000A5D")]
	CancelRequest
}
