using Cpp2ILInjected;

namespace Epic.OnlineServices.Logging;

[Token(Token = "0x20003D5")]
public sealed class LoggingInterface
{
	[Token(Token = "0x600114B")]
	[Address(RVA = "0x1B83D7C", Offset = "0x1B7FD7C", Length = "0xF0")]
	public static Result SetCallback(LogMessageFunc callback)
	{
		return Result.Success;
	}

	[Token(Token = "0x600114C")]
	[Address(RVA = "0x1B83E6C", Offset = "0x1B7FE6C", Length = "0x8")]
	public static Result SetLogLevel(LogCategory logCategory, LogLevel logLevel)
	{
		return Result.Success;
	}

	[Token(Token = "0x600114D")]
	[Address(RVA = "0x1B83E74", Offset = "0x1B7FE74", Length = "0x8")]
	public LoggingInterface()
	{
	}
}
