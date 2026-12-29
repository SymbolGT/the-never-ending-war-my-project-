using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000064")]
public class MessageWithParty : Message<Party>
{
	[Token(Token = "0x600015F")]
	[Address(RVA = "0x2F67E80", Offset = "0x2F63E80", Length = "0xAC")]
	public MessageWithParty(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
