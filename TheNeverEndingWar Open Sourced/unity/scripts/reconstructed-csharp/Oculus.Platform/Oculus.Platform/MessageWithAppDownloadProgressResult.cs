using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200003F")]
public class MessageWithAppDownloadProgressResult : Message<AppDownloadProgressResult>
{
	[Token(Token = "0x600013A")]
	[Address(RVA = "0x2F665A4", Offset = "0x2F625A4", Length = "0xAC")]
	public MessageWithAppDownloadProgressResult(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
