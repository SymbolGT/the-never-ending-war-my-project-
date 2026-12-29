using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200004B")]
public class MessageWithChallenge : Message<Challenge>
{
	[Token(Token = "0x6000146")]
	[Address(RVA = "0x2F66DB4", Offset = "0x2F62DB4", Length = "0xAC")]
	public MessageWithChallenge(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
