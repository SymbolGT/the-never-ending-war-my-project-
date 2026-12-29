using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000377")]
internal static class OnQueryFileCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40009E7")]
	private static OnQueryFileCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x1700036D")]
	public static OnQueryFileCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6000FCF")]
		[Address(RVA = "0x1B7CD38", Offset = "0x1B78D38", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryFileCompleteCallbackInternal))]
	[Token(Token = "0x6000FD0")]
	[Address(RVA = "0x1B7CC84", Offset = "0x1B78C84", Length = "0xB4")]
	public static void EntryPoint(ref QueryFileCallbackInfoInternal data)
	{
	}
}
