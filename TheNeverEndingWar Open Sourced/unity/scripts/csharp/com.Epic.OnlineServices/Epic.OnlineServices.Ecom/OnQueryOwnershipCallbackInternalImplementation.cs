using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005F4")]
internal static class OnQueryOwnershipCallbackInternalImplementation
{
	[Token(Token = "0x400106B")]
	private static OnQueryOwnershipCallbackInternal s_Delegate;

	[Token(Token = "0x17000606")]
	public static OnQueryOwnershipCallbackInternal Delegate
	{
		[Token(Token = "0x6001948")]
		[Address(RVA = "0x1BA47CC", Offset = "0x1BA07CC", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryOwnershipCallbackInternal))]
	[Token(Token = "0x6001949")]
	[Address(RVA = "0x1BA6EF4", Offset = "0x1BA2EF4", Length = "0xB0")]
	public static void EntryPoint(ref QueryOwnershipCallbackInfoInternal data)
	{
	}
}
