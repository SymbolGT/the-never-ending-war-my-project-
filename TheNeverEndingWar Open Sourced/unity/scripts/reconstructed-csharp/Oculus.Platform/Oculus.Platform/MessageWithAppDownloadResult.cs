using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000040")]
public class MessageWithAppDownloadResult : Message<AppDownloadResult>
{
	[Token(Token = "0x600013B")]
	[Address(RVA = "0x2F66650", Offset = "0x2F62650", Length = "0xAC")]
	public MessageWithAppDownloadResult(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
