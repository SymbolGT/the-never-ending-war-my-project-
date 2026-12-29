using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200004A")]
public class MessageWithBlockedUserList : Message<BlockedUserList>
{
	[Token(Token = "0x6000145")]
	[Address(RVA = "0x2F66D08", Offset = "0x2F62D08", Length = "0xAC")]
	public MessageWithBlockedUserList(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
