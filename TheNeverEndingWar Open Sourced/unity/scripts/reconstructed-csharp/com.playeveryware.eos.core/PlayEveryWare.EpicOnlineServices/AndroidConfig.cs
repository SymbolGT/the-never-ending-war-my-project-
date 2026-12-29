using System;

namespace PlayEveryWare.EpicOnlineServices;

[ConfigGroup("Android Config", new string[] { "Android-Specific Options", "Deployment", "Flags", "Tick Budgets", "Overlay Options" }, false)]
[Token(Token = "0x200000D")]
public class AndroidConfig : PlatformConfig
{
	[ConfigField("Google Login Client ID", ConfigFieldType.Text, "Get your project's Google Login Client ID from the Google Cloud dashboard", 0, "https://console.cloud.google.com/apis/dashboard")]
	[Token(Token = "0x4000013")]
	[FieldOffset(Offset = "0xA0")]
	public string GoogleLoginClientID;

	[ConfigField("Google Login Nonce", ConfigFieldType.Text, "Use a nonce to improve sign-ing security on Android.", 0, "https://developer.android.com/google/play/integrity/classic#nonce")]
	[Token(Token = "0x4000014")]
	[FieldOffset(Offset = "0xA8")]
	public string GoogleLoginNonce;

	[Token(Token = "0x6000026")]
	[Address(RVA = "0x1BD3394", Offset = "0x1BCF394", Length = "0xEC")]
	static AndroidConfig()
	{
		// not recovered: Unmanaged memory load: [3CE0E58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CE0E70]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE0E78]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v58 @ X0_v3+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CE0E60]
		object obj6 = 0;
		Func<System.__Canon> func = new Func<System.__Canon>(obj5, (IntPtr)obj4);
		// not recovered: Method not found @1E4C6BC
	}

	[Token(Token = "0x6000027")]
	[Address(RVA = "0x1BD3480", Offset = "0x1BCF480", Length = "0x8")]
	protected AndroidConfig()
		: base(PlatformManager.Platform.Android)
	{
	}
}
