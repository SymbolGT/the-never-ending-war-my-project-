using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[ConfigGroup("Windows Config", new string[] { "Windows-Specific Options", "Deployment", "Flags", "Tick Budgets", "Overlay Options" }, false)]
[Token(Token = "0x2000085")]
public class WindowsConfig : PlatformConfig
{
	[Token(Token = "0x6000282")]
	[Address(RVA = "0x1BE966C", Offset = "0x1BE566C", Length = "0xEC")]
	static WindowsConfig()
	{
	}

	[Token(Token = "0x6000283")]
	[Address(RVA = "0x1BE9758", Offset = "0x1BE5758", Length = "0x8")]
	protected WindowsConfig()
		: base(PlatformManager.Platform.Unknown)
	{
	}
}
