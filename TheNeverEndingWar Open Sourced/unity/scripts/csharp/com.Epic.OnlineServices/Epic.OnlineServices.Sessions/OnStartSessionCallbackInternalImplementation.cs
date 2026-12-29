using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200015F")]
internal static class OnStartSessionCallbackInternalImplementation
{
	[Token(Token = "0x400048D")]
	private static OnStartSessionCallbackInternal s_Delegate;

	[Token(Token = "0x17000131")]
	public static OnStartSessionCallbackInternal Delegate
	{
		[Token(Token = "0x60007C1")]
		[Address(RVA = "0x1B5A188", Offset = "0x1B56188", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnStartSessionCallbackInternal))]
	[Token(Token = "0x60007C2")]
	[Address(RVA = "0x1B5A0DC", Offset = "0x1B560DC", Length = "0xAC")]
	public static void EntryPoint(ref StartSessionCallbackInfoInternal data)
	{
	}
}
