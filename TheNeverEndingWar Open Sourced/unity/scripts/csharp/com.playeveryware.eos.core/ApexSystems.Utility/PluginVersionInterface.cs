using Cpp2ILInjected;
using Epic.OnlineServices;

namespace ApexSystems.Utility;

[Token(Token = "0x2000002")]
public class PluginVersionInterface
{
	[Token(Token = "0x4000001")]
	public const int MAJOR = 1;

	[Token(Token = "0x4000002")]
	public const int MINOR = 18;

	[Token(Token = "0x4000003")]
	public const int PATCH = 1;

	[Token(Token = "0x4000004")]
	public const int HOTFIX = 2;

	[Token(Token = "0x4000005")]
	public static readonly Utf8String PRODUCT_IDENTIFIER;

	[Token(Token = "0x4000006")]
	public static readonly Utf8String PRODUCT_NAME;

	[Token(Token = "0x6000001")]
	[Address(RVA = "0x1BD2430", Offset = "0x1BCE430", Length = "0x1E0")]
	public static Utf8String GetVersion()
	{
		return null;
	}

	[Token(Token = "0x6000002")]
	[Address(RVA = "0x1BD2610", Offset = "0x1BCE610", Length = "0x8")]
	public PluginVersionInterface()
	{
	}
}
