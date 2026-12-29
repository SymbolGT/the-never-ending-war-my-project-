using System.Collections.Generic;
using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000038")]
public class LogLevelConfig : Config
{
	[Token(Token = "0x4000085")]
	[FieldOffset(Offset = "0x38")]
	public List<LogCategoryLevelPair> LogCategoryLevelPairs;

	[Token(Token = "0x60000C4")]
	[Address(RVA = "0x1BD8F8C", Offset = "0x1BD4F8C", Length = "0xEC")]
	static LogLevelConfig()
	{
	}

	[Token(Token = "0x60000C5")]
	[Address(RVA = "0x1BD9078", Offset = "0x1BD5078", Length = "0x70")]
	protected LogLevelConfig()
		: base(null)
	{
	}
}
