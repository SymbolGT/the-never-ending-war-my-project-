using System;

namespace PlayEveryWare.EpicOnlineServices;

[ConfigGroup("MacOS Config", new string[] { "MacOS-Specific Options", "Deployment", "Flags", "Tick Budgets", "Overlay Options" }, false)]
[Token(Token = "0x2000089")]
public class MacOSConfig : PlatformConfig
{
	[Token(Token = "0x600028C")]
	[Address(RVA = "0x1BE99DC", Offset = "0x1BE59DC", Length = "0xEC")]
	static MacOSConfig()
	{
		// not recovered: Unmanaged memory load: [3CE1B08]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CE1B18]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE1B20]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v58 @ X0_v3+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CE1B10]
		object obj6 = 0;
		Func<System.__Canon> func = new Func<System.__Canon>(obj5, (IntPtr)obj4);
		// not recovered: Method not found @1E4C6BC
	}

	[Token(Token = "0x600028D")]
	[Address(RVA = "0x1BE9AC8", Offset = "0x1BE5AC8", Length = "0x8")]
	protected MacOSConfig()
		: base(PlatformManager.Platform.macOS)
	{
	}
}
