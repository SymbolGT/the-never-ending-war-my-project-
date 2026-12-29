using Cpp2ILInjected;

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
	}

	[Token(Token = "0x6000027")]
	[Address(RVA = "0x1BD3480", Offset = "0x1BCF480", Length = "0x8")]
	protected AndroidConfig()
		: base(PlatformManager.Platform.Unknown)
	{
	}
}
