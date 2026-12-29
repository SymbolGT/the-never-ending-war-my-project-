using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006C4")]
internal static class OnLoginCallbackInternalImplementation
{
	[Token(Token = "0x400123C")]
	private static OnLoginCallbackInternal s_Delegate;

	[Token(Token = "0x170006DC")]
	public static OnLoginCallbackInternal Delegate
	{
		[Token(Token = "0x6001C5C")]
		[Address(RVA = "0x1BB4104", Offset = "0x1BB0104", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnLoginCallbackInternal))]
	[Token(Token = "0x6001C5D")]
	[Address(RVA = "0x1BB4054", Offset = "0x1BB0054", Length = "0xB0")]
	public static void EntryPoint(ref LoginCallbackInfoInternal data)
	{
	}
}
