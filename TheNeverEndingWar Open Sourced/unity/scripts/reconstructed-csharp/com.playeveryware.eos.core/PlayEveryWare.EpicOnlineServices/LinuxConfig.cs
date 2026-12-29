using System;

namespace PlayEveryWare.EpicOnlineServices;

[ConfigGroup("Linux Config", new string[] { "Linux-Specific Options", "Deployment", "Flags", "Tick Budgets", "Overlay Options" }, false)]
[Token(Token = "0x2000083")]
public class LinuxConfig : PlatformConfig
{
	[Token(Token = "0x600027D")]
	[Address(RVA = "0x1BE94B4", Offset = "0x1BE54B4", Length = "0xEC")]
	static LinuxConfig()
	{
		// not recovered: Unmanaged memory load: [3CE1A90]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CE1AA0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE1AA8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v58 @ X0_v3+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CE1A98]
		object obj6 = 0;
		Func<System.__Canon> func = new Func<System.__Canon>(obj5, (IntPtr)obj4);
		// not recovered: Method not found @1E4C6BC
	}

	[Token(Token = "0x600027E")]
	[Address(RVA = "0x1BE95A0", Offset = "0x1BE55A0", Length = "0x8")]
	protected LinuxConfig()
		: base(PlatformManager.Platform.Linux)
	{
	}
}
