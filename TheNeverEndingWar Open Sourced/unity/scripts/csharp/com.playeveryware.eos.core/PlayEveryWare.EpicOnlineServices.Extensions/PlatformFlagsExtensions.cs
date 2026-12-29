using System.Collections.Generic;
using Cpp2ILInjected;
using Epic.OnlineServices.Platform;

namespace PlayEveryWare.EpicOnlineServices.Extensions;

[Token(Token = "0x200008E")]
public static class PlatformFlagsExtensions
{
	[Token(Token = "0x1700003B")]
	[field: Token(Token = "0x400015F")]
	public static Dictionary<string, PlatformFlags> CustomMappings
	{
		[Token(Token = "0x600029B")]
		[Address(RVA = "0x1BEA748", Offset = "0x1BE6748", Length = "0x58")]
		get;
	}

	[Token(Token = "0x600029C")]
	[Address(RVA = "0x1BEA7A0", Offset = "0x1BE67A0", Length = "0x208")]
	public static string GetDescription(this PlatformFlags platformFlags)
	{
		return null;
	}

	[Token(Token = "0x600029D")]
	[Address(RVA = "0x1BEA9A8", Offset = "0x1BE69A8", Length = "0xBC")]
	public static bool TryParse(IList<string> stringFlags, out PlatformFlags result)
	{
		result = default;
		return false;
	}

	[Token(Token = "0x600029E")]
	[Address(RVA = "0x1BD8EFC", Offset = "0x1BD4EFC", Length = "0x4")]
	public static WrappedPlatformFlags Wrap(this PlatformFlags internalFlags)
	{
		return WrappedPlatformFlags.None;
	}

	[Token(Token = "0x600029F")]
	[Address(RVA = "0x1BEAA64", Offset = "0x1BE6A64", Length = "0x8")]
	public static PlatformFlags Unwrap(this WrappedPlatformFlags wrappedFlags)
	{
		return PlatformFlags.None;
	}
}
