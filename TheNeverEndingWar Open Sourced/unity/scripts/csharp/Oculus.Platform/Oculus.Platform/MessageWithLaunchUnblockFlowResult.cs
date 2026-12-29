using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000056")]
public class MessageWithLaunchUnblockFlowResult : Message<LaunchUnblockFlowResult>
{
	[Token(Token = "0x6000151")]
	[Address(RVA = "0x2F67518", Offset = "0x2F63518", Length = "0xAC")]
	public MessageWithLaunchUnblockFlowResult(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
		: base(0uL, 0uL, 0, (string)null, (HorizonStatus)null)
	{
	}
}
