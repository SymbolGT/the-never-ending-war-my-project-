using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000054")]
public class MessageWithLaunchInvitePanelFlowResult : Message<LaunchInvitePanelFlowResult>
{
	[Token(Token = "0x600014F")]
	[Address(RVA = "0x2F673C0", Offset = "0x2F633C0", Length = "0xAC")]
	public MessageWithLaunchInvitePanelFlowResult(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
		: base(0uL, 0uL, 0, (string)null, (HorizonStatus)null)
	{
	}
}
