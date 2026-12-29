using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000489")]
internal static class OnHardMuteMemberCallbackInternalImplementation
{
	[Token(Token = "0x4000D15")]
	private static OnHardMuteMemberCallbackInternal s_Delegate;

	[Token(Token = "0x1700049F")]
	public static OnHardMuteMemberCallbackInternal Delegate
	{
		[Token(Token = "0x60013F2")]
		[Address(RVA = "0x1B8A034", Offset = "0x1B86034", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnHardMuteMemberCallbackInternal))]
	[Token(Token = "0x60013F3")]
	[Address(RVA = "0x1B8F704", Offset = "0x1B8B704", Length = "0xB0")]
	public static void EntryPoint(ref HardMuteMemberCallbackInfoInternal data)
	{
	}
}
