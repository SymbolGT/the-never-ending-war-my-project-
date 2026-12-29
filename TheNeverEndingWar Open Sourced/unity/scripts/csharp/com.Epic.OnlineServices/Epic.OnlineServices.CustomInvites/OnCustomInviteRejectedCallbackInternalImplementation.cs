using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x200064A")]
internal static class OnCustomInviteRejectedCallbackInternalImplementation
{
	[Token(Token = "0x4001139")]
	private static OnCustomInviteRejectedCallbackInternal s_Delegate;

	[Token(Token = "0x17000661")]
	public static OnCustomInviteRejectedCallbackInternal Delegate
	{
		[Token(Token = "0x6001A8C")]
		[Address(RVA = "0x1BA9534", Offset = "0x1BA5534", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnCustomInviteRejectedCallbackInternal))]
	[Token(Token = "0x6001A8D")]
	[Address(RVA = "0x1BAC2A0", Offset = "0x1BA82A0", Length = "0xB0")]
	public static void EntryPoint(ref CustomInviteRejectedCallbackInfoInternal data)
	{
	}
}
