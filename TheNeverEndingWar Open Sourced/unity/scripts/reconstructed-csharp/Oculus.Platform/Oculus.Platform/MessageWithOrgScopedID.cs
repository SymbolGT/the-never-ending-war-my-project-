using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000063")]
public class MessageWithOrgScopedID : Message<OrgScopedID>
{
	[Token(Token = "0x600015E")]
	[Address(RVA = "0x2F67DD4", Offset = "0x2F63DD4", Length = "0xAC")]
	public MessageWithOrgScopedID(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
