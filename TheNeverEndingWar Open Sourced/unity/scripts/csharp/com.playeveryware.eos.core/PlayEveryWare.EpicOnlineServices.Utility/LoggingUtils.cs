using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices.Utility;

[Token(Token = "0x200009D")]
public static class LoggingUtils
{
	[Token(Token = "0x400017F")]
	public const int DefaultPreserveChars = 3;

	[Token(Token = "0x1700003F")]
	public static bool ShouldRedactValues
	{
		[Token(Token = "0x60002DA")]
		[Address(RVA = "0x1BECF04", Offset = "0x1BE8F04", Length = "0x5C")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x60002DB")]
	[Address(RVA = "0x1F2BC64", Offset = "0x1F27C64", Length = "0x28")]
	public static string Redact<T>(T value, int preserveChars = 3)
	{
		return null;
	}

	[Token(Token = "0x60002DC")]
	[Address(RVA = "0x1BECF60", Offset = "0x1BE8F60", Length = "0xE8")]
	public static string Redact(string value, int preserveChars = 3)
	{
		return null;
	}
}
