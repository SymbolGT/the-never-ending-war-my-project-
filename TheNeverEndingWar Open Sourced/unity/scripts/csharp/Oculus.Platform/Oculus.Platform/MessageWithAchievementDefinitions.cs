using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x200003C")]
public class MessageWithAchievementDefinitions : Message<AchievementDefinitionList>
{
	[Token(Token = "0x6000137")]
	[Address(RVA = "0x2F663A0", Offset = "0x2F623A0", Length = "0xAC")]
	public MessageWithAchievementDefinitions(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status)
		: base(0uL, 0uL, 0, (string)null, (HorizonStatus)null)
	{
	}
}
