using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007E6")]
internal static class OnDeletePersistentAuthCallbackInternalImplementation
{
	[Token(Token = "0x4001610")]
	private static OnDeletePersistentAuthCallbackInternal s_Delegate;

	[Token(Token = "0x17000826")]
	public static OnDeletePersistentAuthCallbackInternal Delegate
	{
		[Token(Token = "0x60020DE")]
		[Address(RVA = "0x1BC32EC", Offset = "0x1BBF2EC", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnDeletePersistentAuthCallbackInternal))]
	[Token(Token = "0x60020DF")]
	[Address(RVA = "0x1BC57A4", Offset = "0x1BC17A4", Length = "0xAC")]
	public static void EntryPoint(ref DeletePersistentAuthCallbackInfoInternal data)
	{
	}
}
