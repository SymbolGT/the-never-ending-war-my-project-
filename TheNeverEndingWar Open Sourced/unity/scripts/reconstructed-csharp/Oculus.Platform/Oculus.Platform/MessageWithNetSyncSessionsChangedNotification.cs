using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000060")]
public class MessageWithNetSyncSessionsChangedNotification : Message<NetSyncSessionsChangedNotification>
{
	[Token(Token = "0x600015B")]
	[Address(RVA = "0x2F67BD0", Offset = "0x2F63BD0", Length = "0xAC")]
	public MessageWithNetSyncSessionsChangedNotification(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
