using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000044")]
public class MessageWithAssetDetailsList : Message<AssetDetailsList>
{
	[Token(Token = "0x600013F")]
	[Address(RVA = "0x2F66900", Offset = "0x2F62900", Length = "0xAC")]
	public MessageWithAssetDetailsList(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
