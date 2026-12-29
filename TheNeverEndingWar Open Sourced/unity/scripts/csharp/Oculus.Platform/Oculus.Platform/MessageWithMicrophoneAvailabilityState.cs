using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200005D")]
public class MessageWithMicrophoneAvailabilityState : Message<MicrophoneAvailabilityState>
{
	[Token(Token = "0x6000158")]
	[Address(RVA = "0x2F679CC", Offset = "0x2F639CC", Length = "0xAC")]
	public MessageWithMicrophoneAvailabilityState(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
		: base(0uL, 0uL, 0, (string)null, (HorizonStatus)null)
	{
	}
}
