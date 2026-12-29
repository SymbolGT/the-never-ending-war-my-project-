using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200013B")]
internal static class OnEndSessionCallbackInternalImplementation
{
	[Token(Token = "0x4000481")]
	private static OnEndSessionCallbackInternal s_Delegate;

	[Token(Token = "0x17000125")]
	public static OnEndSessionCallbackInternal Delegate
	{
		[Token(Token = "0x6000749")]
		[Address(RVA = "0x1B56B58", Offset = "0x1B52B58", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnEndSessionCallbackInternal))]
	[Token(Token = "0x600074A")]
	[Address(RVA = "0x1B56AAC", Offset = "0x1B52AAC", Length = "0xAC")]
	public static void EntryPoint(ref EndSessionCallbackInfoInternal data)
	{
	}
}
