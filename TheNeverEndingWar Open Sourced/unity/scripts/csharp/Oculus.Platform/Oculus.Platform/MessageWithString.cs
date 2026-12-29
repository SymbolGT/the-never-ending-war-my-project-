using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x2000070")]
public class MessageWithString : Message<string>
{
	[Token(Token = "0x600016B")]
	[Address(RVA = "0x2F68690", Offset = "0x2F64690", Length = "0xAC")]
	public MessageWithString(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
		: base(0uL, 0uL, 0, (string)null, (HorizonStatus)null)
	{
	}
}
