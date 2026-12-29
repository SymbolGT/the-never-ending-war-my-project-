using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000049")]
public class MessageWithAvatarEditorResult : Message<AvatarEditorResult>
{
	[Token(Token = "0x6000144")]
	[Address(RVA = "0x2F66C5C", Offset = "0x2F62C5C", Length = "0xAC")]
	public MessageWithAvatarEditorResult(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
