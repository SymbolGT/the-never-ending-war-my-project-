using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x20000D7")]
public static class RuntimeTest
{
	[Token(Token = "0x6000311")]
	[Address(RVA = "0x2F89720", Offset = "0x2F85720", Length = "0x218")]
	public static Request<string> GetMakeRequestResponse()
	{
		return null;
	}

	[Token(Token = "0x6000312")]
	[Address(RVA = "0x2F89938", Offset = "0x2F85938", Length = "0x218")]
	public static Request<string> MakeRequestThrowsError()
	{
		return null;
	}

	[Token(Token = "0x6000313")]
	[Address(RVA = "0x2F89B50", Offset = "0x2F85B50", Length = "0x1CC")]
	public static void SetGetMakeSessionResponseNotificationCallback(Message<string>.Callback callback)
	{
	}
}
