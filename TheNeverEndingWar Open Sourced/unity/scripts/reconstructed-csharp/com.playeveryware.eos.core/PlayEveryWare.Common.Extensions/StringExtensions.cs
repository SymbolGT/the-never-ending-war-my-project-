
namespace PlayEveryWare.Common.Extensions;

[Token(Token = "0x200000C")]
public static class StringExtensions
{
	[Token(Token = "0x6000025")]
	[Address(RVA = "0x1BD3360", Offset = "0x1BCF360", Length = "0x34")]
	public static ulong ToUlong(this string value, ulong defaultValue = 0uL)
	{
		bool flag = ulong.TryParse(value, out var _);
		bool flag2 = !flag;
		object obj = !flag2;
		object obj2 = ~obj;
		if (obj2 == null)
		{
			return 0uL;
		}
		return defaultValue;
	}
}
