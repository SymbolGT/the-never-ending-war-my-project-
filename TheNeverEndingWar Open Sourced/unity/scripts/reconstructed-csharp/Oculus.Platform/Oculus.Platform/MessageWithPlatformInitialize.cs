using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000077")]
public class MessageWithPlatformInitialize : Message<PlatformInitialize>
{
	[Token(Token = "0x6000172")]
	[Address(RVA = "0x2F68B44", Offset = "0x2F64B44", Length = "0xAC")]
	public MessageWithPlatformInitialize(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
