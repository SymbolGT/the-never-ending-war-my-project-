using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x200032C")]
internal static class OnPresenceChangedCallbackInternalImplementation
{
	[Token(Token = "0x4000935")]
	private static OnPresenceChangedCallbackInternal s_Delegate;

	[Token(Token = "0x17000326")]
	public static OnPresenceChangedCallbackInternal Delegate
	{
		[Token(Token = "0x6000EBE")]
		[Address(RVA = "0x1B78120", Offset = "0x1B74120", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnPresenceChangedCallbackInternal))]
	[Token(Token = "0x6000EBF")]
	[Address(RVA = "0x1B7806C", Offset = "0x1B7406C", Length = "0xB4")]
	public static void EntryPoint(ref PresenceChangedCallbackInfoInternal data)
	{
	}
}
