using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000055")]
public class MessageWithLaunchReportFlowResult : Message<LaunchReportFlowResult>
{
	[Token(Token = "0x6000150")]
	[Address(RVA = "0x2F6746C", Offset = "0x2F6346C", Length = "0xAC")]
	public MessageWithLaunchReportFlowResult(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
		: base(0uL, 0uL, 0, (string)null, (HorizonStatus)null)
	{
	}
}
