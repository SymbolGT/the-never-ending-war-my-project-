using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000068")]
public class MessageWithProductList : Message<ProductList>
{
	[Token(Token = "0x6000163")]
	[Address(RVA = "0x2F68130", Offset = "0x2F64130", Length = "0xAC")]
	public MessageWithProductList(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
		: base(0uL, 0uL, 0, (string)null, (HorizonStatus)null)
	{
	}
}
