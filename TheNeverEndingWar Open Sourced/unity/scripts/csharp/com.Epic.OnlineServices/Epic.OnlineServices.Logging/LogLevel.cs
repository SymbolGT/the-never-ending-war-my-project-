using Cpp2ILInjected;

namespace Epic.OnlineServices.Logging;

[Token(Token = "0x20003CF")]
public enum LogLevel
{
	[Token(Token = "0x4000B00")]
	Off = 0,
	[Token(Token = "0x4000B01")]
	Fatal = 100,
	[Token(Token = "0x4000B02")]
	Error = 200,
	[Token(Token = "0x4000B03")]
	Warning = 300,
	[Token(Token = "0x4000B04")]
	Info = 400,
	[Token(Token = "0x4000B05")]
	Verbose = 500,
	[Token(Token = "0x4000B06")]
	VeryVerbose = 600
}
