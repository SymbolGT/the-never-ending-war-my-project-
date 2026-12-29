using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x20001FC")]
public enum RTCDataStatus
{
	[Token(Token = "0x4000641")]
	Unsupported,
	[Token(Token = "0x4000642")]
	Enabled,
	[Token(Token = "0x4000643")]
	Disabled
}
