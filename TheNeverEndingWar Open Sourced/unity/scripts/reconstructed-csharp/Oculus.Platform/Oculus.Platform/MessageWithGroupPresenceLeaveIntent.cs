using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000050")]
public class MessageWithGroupPresenceLeaveIntent : Message<GroupPresenceLeaveIntent>
{
	[Token(Token = "0x600014B")]
	[Address(RVA = "0x2F67110", Offset = "0x2F63110", Length = "0xAC")]
	public MessageWithGroupPresenceLeaveIntent(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
