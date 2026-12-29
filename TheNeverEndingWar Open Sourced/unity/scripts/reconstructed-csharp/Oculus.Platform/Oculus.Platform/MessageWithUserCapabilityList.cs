using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000075")]
public class MessageWithUserCapabilityList : Message<UserCapabilityList>
{
	[Token(Token = "0x6000170")]
	[Address(RVA = "0x2F689EC", Offset = "0x2F649EC", Length = "0xAC")]
	public MessageWithUserCapabilityList(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
