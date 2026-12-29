using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000042")]
public class MessageWithApplicationVersion : Message<ApplicationVersion>
{
	[Token(Token = "0x600013D")]
	[Address(RVA = "0x2F667A8", Offset = "0x2F627A8", Length = "0xAC")]
	public MessageWithApplicationVersion(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
