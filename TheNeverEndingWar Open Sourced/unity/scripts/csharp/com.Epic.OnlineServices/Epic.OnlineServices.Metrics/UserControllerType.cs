using Cpp2ILInjected;

namespace Epic.OnlineServices.Metrics;

[Token(Token = "0x20003CD")]
public enum UserControllerType
{
	[Token(Token = "0x4000AD8")]
	Unknown,
	[Token(Token = "0x4000AD9")]
	MouseKeyboard,
	[Token(Token = "0x4000ADA")]
	GamepadControl,
	[Token(Token = "0x4000ADB")]
	TouchControl
}
