using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000076")]
public class MessageWithUserProof : Message<UserProof>
{
	[Token(Token = "0x6000171")]
	[Address(RVA = "0x2F68A98", Offset = "0x2F64A98", Length = "0xAC")]
	public MessageWithUserProof(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
