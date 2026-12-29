using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200007D")]
public static class AbuseReport
{
	[Token(Token = "0x6000184")]
	[Address(RVA = "0x2F69064", Offset = "0x2F65064", Length = "0x28C")]
	public static Request<LaunchReportFlowResult> LaunchAdvancedReportFlow(string contentId, AdvancedAbuseReportOptions abuseReportOptions = null)
	{
		return null;
	}

	[Token(Token = "0x6000185")]
	[Address(RVA = "0x2F692F0", Offset = "0x2F652F0", Length = "0x274")]
	public static Request ReportRequestHandled(ReportRequestResponse response)
	{
		return null;
	}

	[Token(Token = "0x6000186")]
	[Address(RVA = "0x2F69564", Offset = "0x2F65564", Length = "0x1D0")]
	public static void SetReportButtonPressedNotificationCallback(Message<string>.Callback callback)
	{
	}
}
