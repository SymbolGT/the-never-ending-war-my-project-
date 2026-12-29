using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x200076F")]
internal static class OnClientIntegrityViolatedCallbackInternalImplementation
{
	[Token(Token = "0x4001475")]
	private static OnClientIntegrityViolatedCallbackInternal s_Delegate;

	[Token(Token = "0x1700078F")]
	public static OnClientIntegrityViolatedCallbackInternal Delegate
	{
		[Token(Token = "0x6001ED4")]
		[Address(RVA = "0x1BBBB38", Offset = "0x1BB7B38", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnClientIntegrityViolatedCallbackInternal))]
	[Token(Token = "0x6001ED5")]
	[Address(RVA = "0x1BBDC00", Offset = "0x1BB9C00", Length = "0xB4")]
	public static void EntryPoint(ref OnClientIntegrityViolatedCallbackInfoInternal data)
	{
	}
}
