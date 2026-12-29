using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200006E")]
public class MessageWithSendInvitesResult : Message<SendInvitesResult>
{
	[Token(Token = "0x6000169")]
	[Address(RVA = "0x2F68538", Offset = "0x2F64538", Length = "0xAC")]
	public MessageWithSendInvitesResult(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
		: base(0uL, 0uL, 0, (string)null, (HorizonStatus)null)
	{
	}
}
