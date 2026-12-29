using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000062")]
public class MessageWithNetSyncVoipAttenuationValueList : Message<NetSyncVoipAttenuationValueList>
{
	[Token(Token = "0x600015D")]
	[Address(RVA = "0x2F67D28", Offset = "0x2F63D28", Length = "0xAC")]
	public MessageWithNetSyncVoipAttenuationValueList(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
		: base(0uL, 0uL, 0, (string)null, (HorizonStatus)null)
	{
	}
}
