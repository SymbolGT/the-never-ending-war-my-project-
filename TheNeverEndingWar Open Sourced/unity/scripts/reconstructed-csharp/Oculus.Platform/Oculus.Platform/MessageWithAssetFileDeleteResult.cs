using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000045")]
public class MessageWithAssetFileDeleteResult : Message<AssetFileDeleteResult>
{
	[Token(Token = "0x6000140")]
	[Address(RVA = "0x2F669AC", Offset = "0x2F629AC", Length = "0xAC")]
	public MessageWithAssetFileDeleteResult(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
