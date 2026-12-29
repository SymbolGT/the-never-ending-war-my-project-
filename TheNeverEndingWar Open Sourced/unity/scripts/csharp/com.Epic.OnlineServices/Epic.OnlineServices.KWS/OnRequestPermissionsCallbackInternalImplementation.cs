using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000532")]
internal static class OnRequestPermissionsCallbackInternalImplementation
{
	[Token(Token = "0x4000E2C")]
	private static OnRequestPermissionsCallbackInternal s_Delegate;

	[Token(Token = "0x17000522")]
	public static OnRequestPermissionsCallbackInternal Delegate
	{
		[Token(Token = "0x6001645")]
		[Address(RVA = "0x1B9A648", Offset = "0x1B96648", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnRequestPermissionsCallbackInternal))]
	[Token(Token = "0x6001646")]
	[Address(RVA = "0x1B9A594", Offset = "0x1B96594", Length = "0xB4")]
	public static void EntryPoint(ref RequestPermissionsCallbackInfoInternal data)
	{
	}
}
