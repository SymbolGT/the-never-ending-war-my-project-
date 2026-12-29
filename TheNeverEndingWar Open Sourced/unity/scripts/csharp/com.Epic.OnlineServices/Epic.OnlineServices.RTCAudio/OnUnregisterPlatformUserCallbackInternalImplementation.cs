using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000262")]
internal static class OnUnregisterPlatformUserCallbackInternalImplementation
{
	[Token(Token = "0x4000704")]
	private static OnUnregisterPlatformUserCallbackInternal s_Delegate;

	[Token(Token = "0x17000236")]
	public static OnUnregisterPlatformUserCallbackInternal Delegate
	{
		[Token(Token = "0x6000B7D")]
		[Address(RVA = "0x1B69E38", Offset = "0x1B65E38", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnUnregisterPlatformUserCallbackInternal))]
	[Token(Token = "0x6000B7E")]
	[Address(RVA = "0x1B69D84", Offset = "0x1B65D84", Length = "0xB4")]
	public static void EntryPoint(ref OnUnregisterPlatformUserCallbackInfoInternal data)
	{
	}
}
