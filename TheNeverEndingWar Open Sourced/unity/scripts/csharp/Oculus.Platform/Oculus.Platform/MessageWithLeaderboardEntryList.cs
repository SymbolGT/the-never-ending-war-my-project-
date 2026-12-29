using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000058")]
public class MessageWithLeaderboardEntryList : Message<LeaderboardEntryList>
{
	[Token(Token = "0x6000153")]
	[Address(RVA = "0x2F67670", Offset = "0x2F63670", Length = "0xAC")]
	public MessageWithLeaderboardEntryList(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
		: base(0uL, 0uL, 0, (string)null, (HorizonStatus)null)
	{
	}
}
