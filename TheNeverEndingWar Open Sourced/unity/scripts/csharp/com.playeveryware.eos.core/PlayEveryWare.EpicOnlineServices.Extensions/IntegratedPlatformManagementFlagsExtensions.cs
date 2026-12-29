using System.Collections.Generic;
using Cpp2ILInjected;
using Epic.OnlineServices.IntegratedPlatform;

namespace PlayEveryWare.EpicOnlineServices.Extensions;

[Token(Token = "0x200008D")]
public static class IntegratedPlatformManagementFlagsExtensions
{
	[Token(Token = "0x1700003A")]
	[field: Token(Token = "0x400015E")]
	public static Dictionary<string, IntegratedPlatformManagementFlags> CustomMappings
	{
		[Token(Token = "0x6000297")]
		[Address(RVA = "0x1BEA0A0", Offset = "0x1BE60A0", Length = "0x58")]
		get;
	}

	[Token(Token = "0x6000298")]
	[Address(RVA = "0x1BEA0F8", Offset = "0x1BE60F8", Length = "0x1A8")]
	public static string GetDescription(this IntegratedPlatformManagementFlags flags)
	{
		return null;
	}

	[Token(Token = "0x6000299")]
	[Address(RVA = "0x1BEA2A0", Offset = "0x1BE62A0", Length = "0xBC")]
	public static bool TryParse(IList<string> stringFlags, out IntegratedPlatformManagementFlags flags)
	{
		flags = default;
		return false;
	}
}
