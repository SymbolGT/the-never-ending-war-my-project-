using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000138")]
internal static class OnDestroySessionCallbackInternalImplementation
{
	[Token(Token = "0x4000480")]
	private static OnDestroySessionCallbackInternal s_Delegate;

	[Token(Token = "0x17000124")]
	public static OnDestroySessionCallbackInternal Delegate
	{
		[Token(Token = "0x600073F")]
		[Address(RVA = "0x1B566D8", Offset = "0x1B526D8", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnDestroySessionCallbackInternal))]
	[Token(Token = "0x6000740")]
	[Address(RVA = "0x1B5662C", Offset = "0x1B5262C", Length = "0xAC")]
	public static void EntryPoint(ref DestroySessionCallbackInfoInternal data)
	{
	}
}
