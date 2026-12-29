using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000061")]
public class MessageWithNetSyncSetSessionPropertyResult : Message<NetSyncSetSessionPropertyResult>
{
	[Token(Token = "0x600015C")]
	[Address(RVA = "0x2F67C7C", Offset = "0x2F63C7C", Length = "0xAC")]
	public MessageWithNetSyncSetSessionPropertyResult(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
		: base(0uL, 0uL, 0, (string)null, (HorizonStatus)null)
	{
	}
}
