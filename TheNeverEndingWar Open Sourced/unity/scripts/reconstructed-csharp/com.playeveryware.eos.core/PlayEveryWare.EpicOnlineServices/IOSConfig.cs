using System;

namespace PlayEveryWare.EpicOnlineServices;

[ConfigGroup("EOS Config", new string[] { "iOS-Specific Options", "Deployment", "Flags", "Tick Budgets", "Overlay Options" }, false)]
[Token(Token = "0x2000087")]
public class IOSConfig : PlatformConfig
{
	[Token(Token = "0x6000287")]
	[Address(RVA = "0x1BE9824", Offset = "0x1BE5824", Length = "0xEC")]
	static IOSConfig()
	{
		// not recovered: Unmanaged memory load: [3CE1AE0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CE1AF0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE1AF8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v58 @ X0_v3+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CE1AE8]
		object obj6 = 0;
		Func<System.__Canon> func = new Func<System.__Canon>(obj5, (IntPtr)obj4);
		// not recovered: Method not found @1E4C6BC
	}

	[Token(Token = "0x6000288")]
	[Address(RVA = "0x1BE9910", Offset = "0x1BE5910", Length = "0x8")]
	protected IOSConfig()
		: base(PlatformManager.Platform.iOS)
	{
	}
}
