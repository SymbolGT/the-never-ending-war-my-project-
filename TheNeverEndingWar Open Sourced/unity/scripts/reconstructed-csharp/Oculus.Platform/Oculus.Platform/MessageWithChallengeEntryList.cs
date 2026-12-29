using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200004D")]
public class MessageWithChallengeEntryList : Message<ChallengeEntryList>
{
	[Token(Token = "0x6000148")]
	[Address(RVA = "0x2F66F0C", Offset = "0x2F62F0C", Length = "0xAC")]
	public MessageWithChallengeEntryList(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
