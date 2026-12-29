
namespace PlayEveryWare.EpicOnlineServices.Utility;

[Token(Token = "0x2000093")]
public static class SafeTranslatorUtility
{
	[Token(Token = "0x60002B1")]
	[Address(RVA = "0x1BEAE34", Offset = "0x1BE6E34", Length = "0x14")]
	public static bool TryConvert(int value, out uint output)
	{
		int num = ~value;
		bool result = (byte)(num >> 31) != 0;
		output.m_value = (uint)value;
		return result;
	}

	[Token(Token = "0x60002B2")]
	[Address(RVA = "0x1BEAE48", Offset = "0x1BE6E48", Length = "0x14")]
	public static bool TryConvert(uint value, out int output)
	{
		int num = (int)(~value);
		bool result = (byte)(num >> 31) != 0;
		output.m_value = (int)value;
		return result;
	}

	[Token(Token = "0x60002B3")]
	[Address(RVA = "0x1BEAE5C", Offset = "0x1BE6E5C", Length = "0x14")]
	public static bool TryConvert(ulong value, out long output)
	{
		long num = (long)value >> 63;
		output.m_value = (long)value;
		return (byte)(num ^ 1) != 0;
	}

	[Token(Token = "0x60002B4")]
	[Address(RVA = "0x1BEAE70", Offset = "0x1BE6E70", Length = "0x14")]
	public static bool TryConvert(long value, out ulong output)
	{
		long num = value >> 63;
		output.m_value = (ulong)value;
		return (byte)(num ^ 1) != 0;
	}
}
