using System;

namespace PlayEveryWare.EpicOnlineServices;

[ConfigGroup("Windows Config", new string[] { "Windows-Specific Options", "Deployment", "Flags", "Tick Budgets", "Overlay Options" }, false)]
[Token(Token = "0x2000085")]
public class WindowsConfig : PlatformConfig
{
	[Token(Token = "0x6000282")]
	[Address(RVA = "0x1BE966C", Offset = "0x1BE566C", Length = "0xEC")]
	static WindowsConfig()
	{
		// not recovered: Unmanaged memory load: [3CE1AB8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CE1AC8]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE1AD0]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v58 @ X0_v3+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CE1AC0]
		object obj6 = 0;
		Func<System.__Canon> func = new Func<System.__Canon>(obj5, (IntPtr)obj4);
		// not recovered: Method not found @1E4C6BC
	}

	[Token(Token = "0x6000283")]
	[Address(RVA = "0x1BE9758", Offset = "0x1BE5758", Length = "0x8")]
	protected WindowsConfig()
		: base(PlatformManager.Platform.Windows)
	{
	}
}
