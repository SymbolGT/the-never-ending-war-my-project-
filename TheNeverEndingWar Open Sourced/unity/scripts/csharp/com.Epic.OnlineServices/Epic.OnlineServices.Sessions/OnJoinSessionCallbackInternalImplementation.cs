using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000141")]
internal static class OnJoinSessionCallbackInternalImplementation
{
	[Token(Token = "0x4000483")]
	private static OnJoinSessionCallbackInternal s_Delegate;

	[Token(Token = "0x17000127")]
	public static OnJoinSessionCallbackInternal Delegate
	{
		[Token(Token = "0x600075D")]
		[Address(RVA = "0x1B57460", Offset = "0x1B53460", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnJoinSessionCallbackInternal))]
	[Token(Token = "0x600075E")]
	[Address(RVA = "0x1B573B4", Offset = "0x1B533B4", Length = "0xAC")]
	public static void EntryPoint(ref JoinSessionCallbackInfoInternal data)
	{
	}
}
