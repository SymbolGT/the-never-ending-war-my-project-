using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200006C")]
public class MessageWithRejoinDialogResult : Message<RejoinDialogResult>
{
	[Token(Token = "0x6000167")]
	[Address(RVA = "0x2F683E0", Offset = "0x2F643E0", Length = "0xAC")]
	public MessageWithRejoinDialogResult(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
