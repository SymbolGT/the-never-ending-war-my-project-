using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200004F")]
public class MessageWithGroupPresenceJoinIntent : Message<GroupPresenceJoinIntent>
{
	[Token(Token = "0x600014A")]
	[Address(RVA = "0x2F67064", Offset = "0x2F63064", Length = "0xAC")]
	public MessageWithGroupPresenceJoinIntent(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
		: base(0uL, 0uL, 0, (string)null, (HorizonStatus)null)
	{
	}
}
