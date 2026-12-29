using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000057")]
public class MessageWithLeaderboardList : Message<LeaderboardList>
{
	[Token(Token = "0x6000152")]
	[Address(RVA = "0x2F675C4", Offset = "0x2F635C4", Length = "0xAC")]
	public MessageWithLeaderboardList(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
