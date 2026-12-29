using Cpp2ILInjected;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003B1")]
internal static class OnEnumerateModsCallbackInternalImplementation
{
	[Token(Token = "0x4000A9A")]
	private static OnEnumerateModsCallbackInternal s_Delegate;

	[Token(Token = "0x170003B7")]
	public static OnEnumerateModsCallbackInternal Delegate
	{
		[Token(Token = "0x60010CE")]
		[Address(RVA = "0x1B810B4", Offset = "0x1B7D0B4", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnEnumerateModsCallbackInternal))]
	[Token(Token = "0x60010CF")]
	[Address(RVA = "0x1B81CAC", Offset = "0x1B7DCAC", Length = "0xB0")]
	public static void EntryPoint(ref EnumerateModsCallbackInfoInternal data)
	{
	}
}
