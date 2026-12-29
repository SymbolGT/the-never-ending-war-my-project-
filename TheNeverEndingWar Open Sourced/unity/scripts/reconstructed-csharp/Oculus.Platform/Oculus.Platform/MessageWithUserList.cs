using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000074")]
public class MessageWithUserList : Message<UserList>
{
	[Token(Token = "0x600016F")]
	[Address(RVA = "0x2F68940", Offset = "0x2F64940", Length = "0xAC")]
	public MessageWithUserList(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
