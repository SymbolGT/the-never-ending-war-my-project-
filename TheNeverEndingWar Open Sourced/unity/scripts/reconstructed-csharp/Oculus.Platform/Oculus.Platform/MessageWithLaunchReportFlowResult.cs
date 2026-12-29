using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000055")]
public class MessageWithLaunchReportFlowResult : Message<LaunchReportFlowResult>
{
	[Token(Token = "0x6000150")]
	[Address(RVA = "0x2F6746C", Offset = "0x2F6346C", Length = "0xAC")]
	public MessageWithLaunchReportFlowResult(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
