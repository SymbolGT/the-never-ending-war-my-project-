using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005F1")]
internal static class OnQueryOwnershipBySandboxIdsCallbackInternalImplementation
{
	[Token(Token = "0x400106A")]
	private static OnQueryOwnershipBySandboxIdsCallbackInternal s_Delegate;

	[Token(Token = "0x17000605")]
	public static OnQueryOwnershipBySandboxIdsCallbackInternal Delegate
	{
		[Token(Token = "0x600193E")]
		[Address(RVA = "0x1BA4A94", Offset = "0x1BA0A94", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryOwnershipBySandboxIdsCallbackInternal))]
	[Token(Token = "0x600193F")]
	[Address(RVA = "0x1BA6B24", Offset = "0x1BA2B24", Length = "0xB0")]
	public static void EntryPoint(ref QueryOwnershipBySandboxIdsCallbackInfoInternal data)
	{
	}
}
