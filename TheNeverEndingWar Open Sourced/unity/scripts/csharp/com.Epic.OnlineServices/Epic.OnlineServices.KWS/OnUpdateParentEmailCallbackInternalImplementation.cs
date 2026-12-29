using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000535")]
internal static class OnUpdateParentEmailCallbackInternalImplementation
{
	[Token(Token = "0x4000E2D")]
	private static OnUpdateParentEmailCallbackInternal s_Delegate;

	[Token(Token = "0x17000523")]
	public static OnUpdateParentEmailCallbackInternal Delegate
	{
		[Token(Token = "0x600164F")]
		[Address(RVA = "0x1B9AAD0", Offset = "0x1B96AD0", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnUpdateParentEmailCallbackInternal))]
	[Token(Token = "0x6001650")]
	[Address(RVA = "0x1B9AA1C", Offset = "0x1B96A1C", Length = "0xB4")]
	public static void EntryPoint(ref UpdateParentEmailCallbackInfoInternal data)
	{
	}
}
