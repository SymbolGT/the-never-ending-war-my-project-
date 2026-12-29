using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[ConfigGroup("MacOS Config", new string[] { "MacOS-Specific Options", "Deployment", "Flags", "Tick Budgets", "Overlay Options" }, false)]
[Token(Token = "0x2000089")]
public class MacOSConfig : PlatformConfig
{
	[Token(Token = "0x600028C")]
	[Address(RVA = "0x1BE99DC", Offset = "0x1BE59DC", Length = "0xEC")]
	static MacOSConfig()
	{
	}

	[Token(Token = "0x600028D")]
	[Address(RVA = "0x1BE9AC8", Offset = "0x1BE5AC8", Length = "0x8")]
	protected MacOSConfig()
		: base(PlatformManager.Platform.Unknown)
	{
	}
}
