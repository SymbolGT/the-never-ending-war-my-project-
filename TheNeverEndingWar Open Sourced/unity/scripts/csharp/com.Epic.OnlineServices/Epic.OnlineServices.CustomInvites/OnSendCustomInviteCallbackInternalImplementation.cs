using Cpp2ILInjected;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000660")]
internal static class OnSendCustomInviteCallbackInternalImplementation
{
	[Token(Token = "0x400114B")]
	private static OnSendCustomInviteCallbackInternal s_Delegate;

	[Token(Token = "0x1700066F")]
	public static OnSendCustomInviteCallbackInternal Delegate
	{
		[Token(Token = "0x6001ADC")]
		[Address(RVA = "0x1BAAB80", Offset = "0x1BA6B80", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnSendCustomInviteCallbackInternal))]
	[Token(Token = "0x6001ADD")]
	[Address(RVA = "0x1BADBF4", Offset = "0x1BA9BF4", Length = "0xB0")]
	public static void EntryPoint(ref SendCustomInviteCallbackInfoInternal data)
	{
	}
}
