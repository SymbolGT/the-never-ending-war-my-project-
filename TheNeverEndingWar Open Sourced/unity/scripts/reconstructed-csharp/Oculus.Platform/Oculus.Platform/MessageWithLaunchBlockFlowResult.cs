using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000052")]
public class MessageWithLaunchBlockFlowResult : Message<LaunchBlockFlowResult>
{
	[Token(Token = "0x600014D")]
	[Address(RVA = "0x2F67268", Offset = "0x2F63268", Length = "0xAC")]
	public MessageWithLaunchBlockFlowResult(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
