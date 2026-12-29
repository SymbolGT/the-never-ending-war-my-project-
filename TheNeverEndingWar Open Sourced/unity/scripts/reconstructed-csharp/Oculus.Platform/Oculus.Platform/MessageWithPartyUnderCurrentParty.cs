using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000065")]
public class MessageWithPartyUnderCurrentParty : Message<Party>
{
	[Token(Token = "0x6000160")]
	[Address(RVA = "0x2F67F2C", Offset = "0x2F63F2C", Length = "0xAC")]
	public MessageWithPartyUnderCurrentParty(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
