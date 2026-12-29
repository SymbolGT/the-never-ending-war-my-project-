using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200006F")]
public class MessageWithShareMediaResult : Message<ShareMediaResult>
{
	[Token(Token = "0x600016A")]
	[Address(RVA = "0x2F685E4", Offset = "0x2F645E4", Length = "0xAC")]
	public MessageWithShareMediaResult(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
