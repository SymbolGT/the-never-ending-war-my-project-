using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000072")]
public class MessageWithUser : Message<User>
{
	[Token(Token = "0x600016D")]
	[Address(RVA = "0x2F687E8", Offset = "0x2F647E8", Length = "0xAC")]
	public MessageWithUser(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
