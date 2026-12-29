using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[ConfigGroup("Linux Config", new string[] { "Linux-Specific Options", "Deployment", "Flags", "Tick Budgets", "Overlay Options" }, false)]
[Token(Token = "0x2000083")]
public class LinuxConfig : PlatformConfig
{
	[Token(Token = "0x600027D")]
	[Address(RVA = "0x1BE94B4", Offset = "0x1BE54B4", Length = "0xEC")]
	static LinuxConfig()
	{
	}

	[Token(Token = "0x600027E")]
	[Address(RVA = "0x1BE95A0", Offset = "0x1BE55A0", Length = "0x8")]
	protected LinuxConfig()
		: base(PlatformManager.Platform.Unknown)
	{
	}
}
