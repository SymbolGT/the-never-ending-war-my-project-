using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x20000EB")]
public static class ClientExtensionUtils
{
	[Token(Token = "0x40002B4")]
	public const float DefaultTimeoutSeconds = 2f;

	[Token(Token = "0x6000362")]
	[Address(RVA = "0x2F911B8", Offset = "0x2F8D1B8", Length = "0x218")]
	public static void ExecuteAndWait(Request request, string methodName)
	{
	}

	[Token(Token = "0x6000363")]
	[Address(RVA = "0x1E3FC1C", Offset = "0x1E3BC1C", Length = "0x1FC")]
	public static T ExecuteAndWait<T>(Request<T> request, string methodName)
	{
		return default;
	}
}
