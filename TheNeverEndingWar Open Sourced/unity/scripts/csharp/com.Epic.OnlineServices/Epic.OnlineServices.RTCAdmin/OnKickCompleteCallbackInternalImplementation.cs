using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002B0")]
internal static class OnKickCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40007F7")]
	private static OnKickCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x17000297")]
	public static OnKickCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6000CCC")]
		[Address(RVA = "0x1B6FE1C", Offset = "0x1B6BE1C", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnKickCompleteCallbackInternal))]
	[Token(Token = "0x6000CCD")]
	[Address(RVA = "0x1B6FD70", Offset = "0x1B6BD70", Length = "0xAC")]
	public static void EntryPoint(ref KickCompleteCallbackInfoInternal data)
	{
	}
}
