using System.Collections.Generic;
using Cpp2ILInjected;
using Epic.OnlineServices.Auth;

namespace PlayEveryWare.EpicOnlineServices.Extensions;

[Token(Token = "0x200008C")]
public static class AuthScopeFlagsExtensions
{
	[Token(Token = "0x17000039")]
	[field: Token(Token = "0x400015D")]
	public static Dictionary<string, AuthScopeFlags> CustomMappings
	{
		[Token(Token = "0x6000293")]
		[Address(RVA = "0x1BE9C2C", Offset = "0x1BE5C2C", Length = "0x58")]
		get;
	}

	[Token(Token = "0x6000294")]
	[Address(RVA = "0x1BE9C84", Offset = "0x1BE5C84", Length = "0x184")]
	public static string GetDescription(this AuthScopeFlags flags)
	{
		return null;
	}

	[Token(Token = "0x6000295")]
	[Address(RVA = "0x1BE9E08", Offset = "0x1BE5E08", Length = "0xBC")]
	public static bool TryParse(IList<string> stringFlags, out AuthScopeFlags result)
	{
		result = default;
		return false;
	}
}
