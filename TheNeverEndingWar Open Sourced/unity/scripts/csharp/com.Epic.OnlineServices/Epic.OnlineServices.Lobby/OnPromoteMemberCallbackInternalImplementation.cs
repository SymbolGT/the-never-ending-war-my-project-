using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004B6")]
internal static class OnPromoteMemberCallbackInternalImplementation
{
	[Token(Token = "0x4000D24")]
	private static OnPromoteMemberCallbackInternal s_Delegate;

	[Token(Token = "0x170004AE")]
	public static OnPromoteMemberCallbackInternal Delegate
	{
		[Token(Token = "0x6001488")]
		[Address(RVA = "0x1B8B270", Offset = "0x1B87270", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnPromoteMemberCallbackInternal))]
	[Token(Token = "0x6001489")]
	[Address(RVA = "0x1B93054", Offset = "0x1B8F054", Length = "0xB4")]
	public static void EntryPoint(ref PromoteMemberCallbackInfoInternal data)
	{
	}
}
