using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006C7")]
internal static class OnLoginStatusChangedCallbackInternalImplementation
{
	[Token(Token = "0x400123D")]
	private static OnLoginStatusChangedCallbackInternal s_Delegate;

	[Token(Token = "0x170006DD")]
	public static OnLoginStatusChangedCallbackInternal Delegate
	{
		[Token(Token = "0x6001C66")]
		[Address(RVA = "0x1BB458C", Offset = "0x1BB058C", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnLoginStatusChangedCallbackInternal))]
	[Token(Token = "0x6001C67")]
	[Address(RVA = "0x1BB44D8", Offset = "0x1BB04D8", Length = "0xB4")]
	public static void EntryPoint(ref LoginStatusChangedCallbackInfoInternal data)
	{
	}
}
