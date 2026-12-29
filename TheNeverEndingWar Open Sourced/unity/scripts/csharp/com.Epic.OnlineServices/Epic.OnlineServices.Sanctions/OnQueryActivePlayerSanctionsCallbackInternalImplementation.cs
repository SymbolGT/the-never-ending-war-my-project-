using Cpp2ILInjected;

namespace Epic.OnlineServices.Sanctions;

[Token(Token = "0x20001D5")]
internal static class OnQueryActivePlayerSanctionsCallbackInternalImplementation
{
	[Token(Token = "0x40005D9")]
	private static OnQueryActivePlayerSanctionsCallbackInternal s_Delegate;

	[Token(Token = "0x170001A7")]
	public static OnQueryActivePlayerSanctionsCallbackInternal Delegate
	{
		[Token(Token = "0x6000974")]
		[Address(RVA = "0x1B619A0", Offset = "0x1B5D9A0", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryActivePlayerSanctionsCallbackInternal))]
	[Token(Token = "0x6000975")]
	[Address(RVA = "0x1B618F0", Offset = "0x1B5D8F0", Length = "0xB0")]
	public static void EntryPoint(ref QueryActivePlayerSanctionsCallbackInfoInternal data)
	{
	}
}
