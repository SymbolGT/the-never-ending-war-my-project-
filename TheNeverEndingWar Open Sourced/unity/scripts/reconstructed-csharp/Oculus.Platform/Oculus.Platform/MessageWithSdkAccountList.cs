using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200006D")]
public class MessageWithSdkAccountList : Message<SdkAccountList>
{
	[Token(Token = "0x6000168")]
	[Address(RVA = "0x2F6848C", Offset = "0x2F6448C", Length = "0xAC")]
	public MessageWithSdkAccountList(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
