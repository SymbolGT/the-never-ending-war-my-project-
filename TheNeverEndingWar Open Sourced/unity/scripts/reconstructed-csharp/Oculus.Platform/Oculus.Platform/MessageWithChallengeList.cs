using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200004C")]
public class MessageWithChallengeList : Message<ChallengeList>
{
	[Token(Token = "0x6000147")]
	[Address(RVA = "0x2F66E60", Offset = "0x2F62E60", Length = "0xAC")]
	public MessageWithChallengeList(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
