using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000529")]
internal static class OnPermissionsUpdateReceivedCallbackInternalImplementation
{
	[Token(Token = "0x4000E29")]
	private static OnPermissionsUpdateReceivedCallbackInternal s_Delegate;

	[Token(Token = "0x1700051F")]
	public static OnPermissionsUpdateReceivedCallbackInternal Delegate
	{
		[Token(Token = "0x6001627")]
		[Address(RVA = "0x1B98618", Offset = "0x1B94618", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnPermissionsUpdateReceivedCallbackInternal))]
	[Token(Token = "0x6001628")]
	[Address(RVA = "0x1B99964", Offset = "0x1B95964", Length = "0xB4")]
	public static void EntryPoint(ref PermissionsUpdateReceivedCallbackInfoInternal data)
	{
	}
}
