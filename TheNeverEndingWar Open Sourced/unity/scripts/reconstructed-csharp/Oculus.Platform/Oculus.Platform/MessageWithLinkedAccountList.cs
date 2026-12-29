using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200005A")]
public class MessageWithLinkedAccountList : Message<LinkedAccountList>
{
	[Token(Token = "0x6000155")]
	[Address(RVA = "0x2F677C8", Offset = "0x2F637C8", Length = "0xAC")]
	public MessageWithLinkedAccountList(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
