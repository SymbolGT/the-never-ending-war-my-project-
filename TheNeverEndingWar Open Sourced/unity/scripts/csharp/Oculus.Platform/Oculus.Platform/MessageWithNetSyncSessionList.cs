using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200005F")]
public class MessageWithNetSyncSessionList : Message<NetSyncSessionList>
{
	[Token(Token = "0x600015A")]
	[Address(RVA = "0x2F67B24", Offset = "0x2F63B24", Length = "0xAC")]
	public MessageWithNetSyncSessionList(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
		: base(0uL, 0uL, 0, (string)null, (HorizonStatus)null)
	{
	}
}
