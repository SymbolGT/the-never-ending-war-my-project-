using Cpp2ILInjected;

namespace PlayEveryWare.Common.Extensions;

[Token(Token = "0x200000C")]
public static class StringExtensions
{
	[Token(Token = "0x6000025")]
	[Address(RVA = "0x1BD3360", Offset = "0x1BCF360", Length = "0x34")]
	public static ulong ToUlong(this string value, ulong defaultValue = 0uL)
	{
		return 0uL;
	}
}
