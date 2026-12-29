using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x200006A")]
public static class WrappedPlatformFlagsExtensions
{
	[Token(Token = "0x6000217")]
	[Address(RVA = "0x1BE7764", Offset = "0x1BE3764", Length = "0xE0")]
	public static bool IsSupported(this WrappedPlatformFlags platformFlags, PlatformManager.Platform platform)
	{
		return false;
	}
}
