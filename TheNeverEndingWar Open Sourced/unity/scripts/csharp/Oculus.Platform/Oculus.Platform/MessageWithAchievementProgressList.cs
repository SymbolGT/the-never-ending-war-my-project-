using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200003D")]
public class MessageWithAchievementProgressList : Message<AchievementProgressList>
{
	[Token(Token = "0x6000138")]
	[Address(RVA = "0x2F6644C", Offset = "0x2F6244C", Length = "0xAC")]
	public MessageWithAchievementProgressList(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
		: base(0uL, 0uL, 0, (string)null, (HorizonStatus)null)
	{
	}
}
