
namespace PlayEveryWare.EpicOnlineServices.Utility;

[Token(Token = "0x200009E")]
public static class LoggingExtensions
{
	[Token(Token = "0x60002DD")]
	[Address(RVA = "0x1F2BB34", Offset = "0x1F27B34", Length = "0x54")]
	public static string Redact<T>(this T value, int preserveChars = 3)
	{
		string value2 = default;
		if (value != (T)(object)0)
		{
			nint num = (nint)value;
			// not recovered: Indirect call: [v32 @ X8_v3 (Il2CppClass<T>)+160] (should have been resolved before IL gen)
		}
		else
		{
			value2 = null;
		}
		return LoggingUtils.Redact(value2, preserveChars);
	}

	[Token(Token = "0x60002DE")]
	[Address(RVA = "0x1BED048", Offset = "0x1BE9048", Length = "0x280")]
	public static string Redact(this string value, int preserveChars = 3)
	{
		return LoggingUtils.Redact(value, preserveChars);
	}
}
