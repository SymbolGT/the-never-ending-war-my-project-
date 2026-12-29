using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x20000DD")]
public static class UserAgeCategory
{
	[Token(Token = "0x600031B")]
	[Address(RVA = "0x2F8A5B4", Offset = "0x2F865B4", Length = "0x218")]
	public static Request<UserAccountAgeCategory> Get()
	{
		return null;
	}

	[Token(Token = "0x600031C")]
	[Address(RVA = "0x2F8A7CC", Offset = "0x2F867CC", Length = "0x274")]
	public static Request Report(AppAgeCategory age_category)
	{
		return null;
	}
}
