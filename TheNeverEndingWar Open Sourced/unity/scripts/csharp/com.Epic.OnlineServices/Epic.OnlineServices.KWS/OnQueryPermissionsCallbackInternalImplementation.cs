using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x200052F")]
internal static class OnQueryPermissionsCallbackInternalImplementation
{
	[Token(Token = "0x4000E2B")]
	private static OnQueryPermissionsCallbackInternal s_Delegate;

	[Token(Token = "0x17000521")]
	public static OnQueryPermissionsCallbackInternal Delegate
	{
		[Token(Token = "0x600163B")]
		[Address(RVA = "0x1B9A1BC", Offset = "0x1B961BC", Length = "0xB8")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryPermissionsCallbackInternal))]
	[Token(Token = "0x600163C")]
	[Address(RVA = "0x1B9A108", Offset = "0x1B96108", Length = "0xB4")]
	public static void EntryPoint(ref QueryPermissionsCallbackInfoInternal data)
	{
	}
}
