using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000051")]
public class MessageWithInvitePanelResultInfo : Message<InvitePanelResultInfo>
{
	[Token(Token = "0x600014C")]
	[Address(RVA = "0x2F671BC", Offset = "0x2F631BC", Length = "0xAC")]
	public MessageWithInvitePanelResultInfo(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
