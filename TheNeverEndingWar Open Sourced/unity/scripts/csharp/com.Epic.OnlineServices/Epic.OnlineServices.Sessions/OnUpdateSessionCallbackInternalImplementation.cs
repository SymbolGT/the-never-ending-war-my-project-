using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000165")]
internal static class OnUpdateSessionCallbackInternalImplementation
{
	[Token(Token = "0x400048F")]
	private static OnUpdateSessionCallbackInternal s_Delegate;

	[Token(Token = "0x17000133")]
	public static OnUpdateSessionCallbackInternal Delegate
	{
		[Token(Token = "0x60007D5")]
		[Address(RVA = "0x1B5AA94", Offset = "0x1B56A94", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnUpdateSessionCallbackInternal))]
	[Token(Token = "0x60007D6")]
	[Address(RVA = "0x1B5A9E4", Offset = "0x1B569E4", Length = "0xB0")]
	public static void EntryPoint(ref UpdateSessionCallbackInfoInternal data)
	{
	}
}
