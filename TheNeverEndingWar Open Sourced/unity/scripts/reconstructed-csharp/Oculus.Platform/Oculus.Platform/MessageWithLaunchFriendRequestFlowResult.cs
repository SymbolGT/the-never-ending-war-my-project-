using System;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000053")]
public class MessageWithLaunchFriendRequestFlowResult : Message<LaunchFriendRequestFlowResult>
{
	[Token(Token = "0x600014E")]
	[Address(RVA = "0x2F67314", Offset = "0x2F63314", Length = "0xAC")]
	public MessageWithLaunchFriendRequestFlowResult(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
	{
		((Message<System.__Canon>)(object)this)._002Ector(requestID, sessionID, cookie, data, status);
	}
}
