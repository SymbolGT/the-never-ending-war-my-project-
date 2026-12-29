using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200006B")]
public class MessageWithPushNotificationResult : Message<PushNotificationResult>
{
	[Token(Token = "0x6000166")]
	[Address(RVA = "0x2F68334", Offset = "0x2F64334", Length = "0xAC")]
	public MessageWithPushNotificationResult(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
		: base(0uL, 0uL, 0, (string)null, (HorizonStatus)null)
	{
	}
}
