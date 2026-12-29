using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000498")]
internal static class OnKickMemberCallbackInternalImplementation
{
	[Token(Token = "0x4000D1A")]
	private static OnKickMemberCallbackInternal s_Delegate;

	[Token(Token = "0x170004A4")]
	public static OnKickMemberCallbackInternal Delegate
	{
		[Token(Token = "0x6001424")]
		[Address(RVA = "0x1B8A9D0", Offset = "0x1B869D0", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnKickMemberCallbackInternal))]
	[Token(Token = "0x6001425")]
	[Address(RVA = "0x1B90A24", Offset = "0x1B8CA24", Length = "0xB4")]
	public static void EntryPoint(ref KickMemberCallbackInfoInternal data)
	{
	}
}
