using Cpp2ILInjected;

namespace Epic.OnlineServices.Version;

[Token(Token = "0x2000028")]
public sealed class VersionInterface
{
	[Token(Token = "0x4000162")]
	public static readonly Utf8String COMPANY_NAME;

	[Token(Token = "0x4000163")]
	public static readonly Utf8String COPYRIGHT_STRING;

	[Token(Token = "0x4000164")]
	public const int HOTFIX = 2;

	[Token(Token = "0x4000165")]
	public const int MAJOR = 1;

	[Token(Token = "0x4000166")]
	public const int MINOR = 20;

	[Token(Token = "0x4000167")]
	public const int PATCH = 1;

	[Token(Token = "0x4000168")]
	public static readonly Utf8String PRODUCT_IDENTIFIER;

	[Token(Token = "0x4000169")]
	public static readonly Utf8String PRODUCT_NAME;

	[Token(Token = "0x6000362")]
	[Address(RVA = "0x1B47A24", Offset = "0x1B43A24", Length = "0x6C")]
	public static Utf8String GetVersion()
	{
		return null;
	}

	[Token(Token = "0x6000363")]
	[Address(RVA = "0x1B47A90", Offset = "0x1B43A90", Length = "0x8")]
	public VersionInterface()
	{
	}
}
