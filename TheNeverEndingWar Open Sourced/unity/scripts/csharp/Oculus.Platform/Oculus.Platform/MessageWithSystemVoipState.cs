using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000071")]
public class MessageWithSystemVoipState : Message<SystemVoipState>
{
	[Token(Token = "0x600016C")]
	[Address(RVA = "0x2F6873C", Offset = "0x2F6473C", Length = "0xAC")]
	public MessageWithSystemVoipState(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
		: base(0uL, 0uL, 0, (string)null, (HorizonStatus)null)
	{
	}
}
