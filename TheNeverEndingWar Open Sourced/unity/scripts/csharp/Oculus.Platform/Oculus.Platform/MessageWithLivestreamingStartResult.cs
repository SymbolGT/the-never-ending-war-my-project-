using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200005B")]
public class MessageWithLivestreamingStartResult : Message<LivestreamingStartResult>
{
	[Token(Token = "0x6000156")]
	[Address(RVA = "0x2F67874", Offset = "0x2F63874", Length = "0xAC")]
	public MessageWithLivestreamingStartResult(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
		: base(0uL, 0uL, 0, (string)null, (HorizonStatus)null)
	{
	}
}
