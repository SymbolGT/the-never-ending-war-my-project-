using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000043")]
public class MessageWithAssetDetails : Message<AssetDetails>
{
	[Token(Token = "0x600013E")]
	[Address(RVA = "0x2F66854", Offset = "0x2F62854", Length = "0xAC")]
	public MessageWithAssetDetails(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
