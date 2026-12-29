using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000067")]
public class MessageWithPartyUpdateNotification : Message<PartyUpdateNotification>
{
	[Token(Token = "0x6000162")]
	[Address(RVA = "0x2F68084", Offset = "0x2F64084", Length = "0xAC")]
	public MessageWithPartyUpdateNotification(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
		: base(0uL, 0uL, 0, (string)null, (HorizonStatus)null)
	{
	}
}
