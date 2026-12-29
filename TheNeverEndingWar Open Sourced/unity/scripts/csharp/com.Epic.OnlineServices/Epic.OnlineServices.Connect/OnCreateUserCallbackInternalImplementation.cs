using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006BB")]
internal static class OnCreateUserCallbackInternalImplementation
{
	[Token(Token = "0x4001239")]
	private static OnCreateUserCallbackInternal s_Delegate;

	[Token(Token = "0x170006D9")]
	public static OnCreateUserCallbackInternal Delegate
	{
		[Token(Token = "0x6001C3E")]
		[Address(RVA = "0x1BB3378", Offset = "0x1BAF378", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnCreateUserCallbackInternal))]
	[Token(Token = "0x6001C3F")]
	[Address(RVA = "0x1BB32C4", Offset = "0x1BAF2C4", Length = "0xB4")]
	public static void EntryPoint(ref CreateUserCallbackInfoInternal data)
	{
	}
}
