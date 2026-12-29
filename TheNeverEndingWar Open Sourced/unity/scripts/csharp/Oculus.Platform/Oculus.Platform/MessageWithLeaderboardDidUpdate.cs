using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x2000059")]
public class MessageWithLeaderboardDidUpdate : Message<bool>
{
	[Token(Token = "0x6000154")]
	[Address(RVA = "0x2F6771C", Offset = "0x2F6371C", Length = "0xAC")]
	public MessageWithLeaderboardDidUpdate(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
		: base(0uL, 0uL, 0, (string)null, (HorizonStatus)null)
	{
	}
}
