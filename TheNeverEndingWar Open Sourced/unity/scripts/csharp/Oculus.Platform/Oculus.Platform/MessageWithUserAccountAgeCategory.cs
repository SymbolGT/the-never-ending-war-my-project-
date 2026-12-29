using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000073")]
public class MessageWithUserAccountAgeCategory : Message<UserAccountAgeCategory>
{
	[Token(Token = "0x600016E")]
	[Address(RVA = "0x2F68894", Offset = "0x2F64894", Length = "0xAC")]
	public MessageWithUserAccountAgeCategory(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
		: base(0uL, 0uL, 0, (string)null, (HorizonStatus)null)
	{
	}
}
