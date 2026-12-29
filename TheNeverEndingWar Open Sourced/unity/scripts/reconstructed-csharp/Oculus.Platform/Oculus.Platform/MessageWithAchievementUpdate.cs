using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200003E")]
public class MessageWithAchievementUpdate : Message<AchievementUpdate>
{
	[Token(Token = "0x6000139")]
	[Address(RVA = "0x2F664F8", Offset = "0x2F624F8", Length = "0xAC")]
	public MessageWithAchievementUpdate(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
