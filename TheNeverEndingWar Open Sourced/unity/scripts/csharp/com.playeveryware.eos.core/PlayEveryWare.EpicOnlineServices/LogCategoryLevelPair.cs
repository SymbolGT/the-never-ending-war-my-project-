using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000037")]
public class LogCategoryLevelPair
{
	[Token(Token = "0x4000083")]
	[FieldOffset(Offset = "0x10")]
	public string Category;

	[Token(Token = "0x4000084")]
	[FieldOffset(Offset = "0x18")]
	public string Level;

	[Token(Token = "0x60000C3")]
	[Address(RVA = "0x1BD8F48", Offset = "0x1BD4F48", Length = "0x44")]
	public LogCategoryLevelPair(string category, string level)
	{
	}
}
