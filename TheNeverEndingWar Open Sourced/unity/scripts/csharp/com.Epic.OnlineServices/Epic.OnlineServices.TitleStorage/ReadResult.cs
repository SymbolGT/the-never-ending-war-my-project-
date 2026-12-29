using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000DD")]
public enum ReadResult
{
	[Token(Token = "0x40003A6")]
	RrContinueReading = 1,
	[Token(Token = "0x40003A7")]
	RrFailRequest,
	[Token(Token = "0x40003A8")]
	RrCancelRequest
}
