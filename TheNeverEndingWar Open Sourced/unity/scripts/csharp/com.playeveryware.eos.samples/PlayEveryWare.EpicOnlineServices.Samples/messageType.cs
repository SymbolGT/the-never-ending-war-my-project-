using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000033")]
public enum messageType
{
	[Token(Token = "0x40000EB")]
	textMessage,
	[Token(Token = "0x40000EC")]
	coordinatesMessage
}
