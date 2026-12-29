using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005F7")]
internal static class OnQueryOwnershipTokenCallbackInternalImplementation
{
	[Token(Token = "0x400106C")]
	private static OnQueryOwnershipTokenCallbackInternal s_Delegate;

	[Token(Token = "0x17000607")]
	public static OnQueryOwnershipTokenCallbackInternal Delegate
	{
		[Token(Token = "0x6001952")]
		[Address(RVA = "0x1BA4D70", Offset = "0x1BA0D70", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryOwnershipTokenCallbackInternal))]
	[Token(Token = "0x6001953")]
	[Address(RVA = "0x1BA72C4", Offset = "0x1BA32C4", Length = "0xB0")]
	public static void EntryPoint(ref QueryOwnershipTokenCallbackInfoInternal data)
	{
	}
}
