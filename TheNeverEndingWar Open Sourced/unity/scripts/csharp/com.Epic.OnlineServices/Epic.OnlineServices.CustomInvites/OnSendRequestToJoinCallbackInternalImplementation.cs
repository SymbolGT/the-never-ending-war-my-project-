using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000666")]
internal static class OnSendRequestToJoinCallbackInternalImplementation
{
	[Token(Token = "0x400114D")]
	private static OnSendRequestToJoinCallbackInternal s_Delegate;

	[Token(Token = "0x17000671")]
	public static OnSendRequestToJoinCallbackInternal Delegate
	{
		[Token(Token = "0x6001AF0")]
		[Address(RVA = "0x1BAAE44", Offset = "0x1BA6E44", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnSendRequestToJoinCallbackInternal))]
	[Token(Token = "0x6001AF1")]
	[Address(RVA = "0x1BAE398", Offset = "0x1BAA398", Length = "0xB0")]
	public static void EntryPoint(ref SendRequestToJoinCallbackInfoInternal data)
	{
	}
}
