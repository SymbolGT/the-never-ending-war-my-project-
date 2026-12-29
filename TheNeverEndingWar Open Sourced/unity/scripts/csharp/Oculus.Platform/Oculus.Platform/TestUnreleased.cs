using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x20000D9")]
public static class TestUnreleased
{
	[Token(Token = "0x6000318")]
	[Address(RVA = "0x2F89F88", Offset = "0x2F85F88", Length = "0x248")]
	public static Request Test(TestUnreleasedOptions options = null)
	{
		return null;
	}

	[Token(Token = "0x6000319")]
	[Address(RVA = "0x2F8A1D0", Offset = "0x2F861D0", Length = "0x1CC")]
	public static void SetUnreleasedNotificationNotificationCallback(Message<string>.Callback callback)
	{
	}

	[Token(Token = "0x600031A")]
	[Address(RVA = "0x2F8A39C", Offset = "0x2F8639C", Length = "0x218")]
	public static Request<string> GetTest()
	{
		return null;
	}
}
