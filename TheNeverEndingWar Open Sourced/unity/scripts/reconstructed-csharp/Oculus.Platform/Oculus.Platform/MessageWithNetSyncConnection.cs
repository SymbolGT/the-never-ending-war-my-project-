using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200005E")]
public class MessageWithNetSyncConnection : Message<NetSyncConnection>
{
	[Token(Token = "0x6000159")]
	[Address(RVA = "0x2F67A78", Offset = "0x2F63A78", Length = "0xAC")]
	public MessageWithNetSyncConnection(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
