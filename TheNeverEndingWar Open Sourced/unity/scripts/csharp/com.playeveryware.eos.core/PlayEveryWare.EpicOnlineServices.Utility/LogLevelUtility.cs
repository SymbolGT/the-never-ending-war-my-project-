using System.Collections.Generic;
using Cpp2ILInjected;
using Epic.OnlineServices.Logging;

namespace PlayEveryWare.EpicOnlineServices.Utility;

[Token(Token = "0x200009C")]
public static class LogLevelUtility
{
	[Token(Token = "0x1700003C")]
	public static string[] LogCategoryStringArray
	{
		[Token(Token = "0x60002D7")]
		[Address(RVA = "0x1BECA9C", Offset = "0x1BE8A9C", Length = "0x64")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700003D")]
	public static string[] LogLevelStringArray
	{
		[Token(Token = "0x60002D8")]
		[Address(RVA = "0x1BECB00", Offset = "0x1BE8B00", Length = "0x64")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700003E")]
	public static List<LogLevel> LogLevelList
	{
		[Token(Token = "0x60002D9")]
		[Address(RVA = "0x1BECB64", Offset = "0x1BE8B64", Length = "0x3A0")]
		get
		{
			return null;
		}
	}
}
