using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000041")]
public class MessageWithApplicationInviteList : Message<ApplicationInviteList>
{
	[Token(Token = "0x600013C")]
	[Address(RVA = "0x2F666FC", Offset = "0x2F626FC", Length = "0xAC")]
	public MessageWithApplicationInviteList(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
