using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x20000D4")]
public static class RateAndReview
{
	[Token(Token = "0x6000300")]
	[Address(RVA = "0x2F87D5C", Offset = "0x2F83D5C", Length = "0x218")]
	public static Request<ApplicationCanViewerRateAndReview> CanLaunchRateAndReview()
	{
		return null;
	}

	[Token(Token = "0x6000301")]
	[Address(RVA = "0x2F87F74", Offset = "0x2F83F74", Length = "0x204")]
	public static Request RateAndReviewLauncher()
	{
		return null;
	}
}
