using Cpp2ILInjected;

namespace Epic.OnlineServices;

[Token(Token = "0x2000014")]
internal interface ICallbackInfo
{
	[Token(Token = "0x60000A4")]
	object GetClientData();

	[Token(Token = "0x60000A5")]
	Result? GetResultCode();
}
