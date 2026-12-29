using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x200034F")]
internal static class SetPresenceCompleteCallbackInternalImplementation
{
	[Token(Token = "0x4000994")]
	private static SetPresenceCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x17000344")]
	public static SetPresenceCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6000F3E")]
		[Address(RVA = "0x1B793BC", Offset = "0x1B753BC", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(SetPresenceCompleteCallbackInternal))]
	[Token(Token = "0x6000F3F")]
	[Address(RVA = "0x1B7A994", Offset = "0x1B76994", Length = "0xB0")]
	public static void EntryPoint(ref SetPresenceCallbackInfoInternal data)
	{
	}
}
