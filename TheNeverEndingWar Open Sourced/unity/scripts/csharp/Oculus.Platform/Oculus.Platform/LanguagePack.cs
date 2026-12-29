using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x20000B8")]
public static class LanguagePack
{
	[Token(Token = "0x6000298")]
	[Address(RVA = "0x2F7CD34", Offset = "0x2F78D34", Length = "0x21C")]
	public static Request<AssetDetails> GetCurrent()
	{
		return null;
	}

	[Token(Token = "0x6000299")]
	[Address(RVA = "0x2F7CF50", Offset = "0x2F78F50", Length = "0x260")]
	public static Request<AssetFileDownloadResult> SetCurrent(string tag)
	{
		return null;
	}
}
