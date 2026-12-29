using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[ConfigGroup("EOS Config", new string[] { "iOS-Specific Options", "Deployment", "Flags", "Tick Budgets", "Overlay Options" }, false)]
[Token(Token = "0x2000087")]
public class IOSConfig : PlatformConfig
{
	[Token(Token = "0x6000287")]
	[Address(RVA = "0x1BE9824", Offset = "0x1BE5824", Length = "0xEC")]
	static IOSConfig()
	{
	}

	[Token(Token = "0x6000288")]
	[Address(RVA = "0x1BE9910", Offset = "0x1BE5910", Length = "0x8")]
	protected IOSConfig()
		: base(PlatformManager.Platform.Unknown)
	{
	}
}
