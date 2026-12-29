using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200004E")]
public class MessageWithDestinationList : Message<DestinationList>
{
	[Token(Token = "0x6000149")]
	[Address(RVA = "0x2F66FB8", Offset = "0x2F62FB8", Length = "0xAC")]
	public MessageWithDestinationList(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		// not recovered: Unmanaged memory load: [3CEE1B8]
		object obj = 0;
		// not recovered: Method not found @3AE3AE8
	}
}
