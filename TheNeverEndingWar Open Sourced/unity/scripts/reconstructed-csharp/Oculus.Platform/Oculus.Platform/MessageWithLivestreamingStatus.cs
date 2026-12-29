using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200005C")]
public class MessageWithLivestreamingStatus : Message<LivestreamingStatus>
{
	[Token(Token = "0x6000157")]
	[Address(RVA = "0x2F67920", Offset = "0x2F63920", Length = "0xAC")]
	public MessageWithLivestreamingStatus(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
