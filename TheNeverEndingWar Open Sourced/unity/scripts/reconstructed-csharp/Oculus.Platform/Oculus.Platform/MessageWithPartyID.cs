using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000066")]
public class MessageWithPartyID : Message<PartyID>
{
	[Token(Token = "0x6000161")]
	[Address(RVA = "0x2F67FD8", Offset = "0x2F63FD8", Length = "0xAC")]
	public MessageWithPartyID(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
