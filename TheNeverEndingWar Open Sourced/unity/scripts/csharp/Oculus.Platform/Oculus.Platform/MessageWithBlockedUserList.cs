using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200004A")]
public class MessageWithBlockedUserList : Message<BlockedUserList>
{
	[Token(Token = "0x6000145")]
	[Address(RVA = "0x2F66D08", Offset = "0x2F62D08", Length = "0xAC")]
	public MessageWithBlockedUserList(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
		: base(0uL, 0uL, 0, (string)null, (HorizonStatus)null)
	{
	}
}
