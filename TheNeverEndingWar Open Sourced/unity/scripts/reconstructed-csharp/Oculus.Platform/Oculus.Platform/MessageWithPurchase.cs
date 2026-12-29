using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000069")]
public class MessageWithPurchase : Message<Purchase>
{
	[Token(Token = "0x6000164")]
	[Address(RVA = "0x2F681DC", Offset = "0x2F641DC", Length = "0xAC")]
	public MessageWithPurchase(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
