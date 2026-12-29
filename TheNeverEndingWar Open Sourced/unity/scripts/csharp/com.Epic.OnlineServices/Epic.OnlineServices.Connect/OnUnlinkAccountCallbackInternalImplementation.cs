using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006D6")]
internal static class OnUnlinkAccountCallbackInternalImplementation
{
	[Token(Token = "0x4001242")]
	private static OnUnlinkAccountCallbackInternal s_Delegate;

	[Token(Token = "0x170006E2")]
	public static OnUnlinkAccountCallbackInternal Delegate
	{
		[Token(Token = "0x6001C98")]
		[Address(RVA = "0x1BB5C34", Offset = "0x1BB1C34", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnUnlinkAccountCallbackInternal))]
	[Token(Token = "0x6001C99")]
	[Address(RVA = "0x1BB5B80", Offset = "0x1BB1B80", Length = "0xB4")]
	public static void EntryPoint(ref UnlinkAccountCallbackInfoInternal data)
	{
	}
}
