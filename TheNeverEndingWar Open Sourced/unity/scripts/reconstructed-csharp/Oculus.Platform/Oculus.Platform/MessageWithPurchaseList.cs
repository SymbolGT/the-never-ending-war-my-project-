using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200006A")]
public class MessageWithPurchaseList : Message<PurchaseList>
{
	[Token(Token = "0x6000165")]
	[Address(RVA = "0x2F68288", Offset = "0x2F64288", Length = "0xAC")]
	public MessageWithPurchaseList(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
