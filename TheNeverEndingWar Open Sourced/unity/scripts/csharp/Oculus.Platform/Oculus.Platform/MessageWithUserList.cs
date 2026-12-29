using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000074")]
public class MessageWithUserList : Message<UserList>
{
	[Token(Token = "0x600016F")]
	[Address(RVA = "0x2F68940", Offset = "0x2F64940", Length = "0xAC")]
	public MessageWithUserList(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
		: base(0uL, 0uL, 0, (string)null, (HorizonStatus)null)
	{
	}
}
