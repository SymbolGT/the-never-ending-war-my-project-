using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000837")]
internal static class OnQueryDefinitionsCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40016ED")]
	private static OnQueryDefinitionsCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x17000886")]
	public static OnQueryDefinitionsCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6002231")]
		[Address(RVA = "0x1BC99E8", Offset = "0x1BC59E8", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryDefinitionsCompleteCallbackInternal))]
	[Token(Token = "0x6002232")]
	[Address(RVA = "0x1BCB770", Offset = "0x1BC7770", Length = "0xAC")]
	public static void EntryPoint(ref OnQueryDefinitionsCompleteCallbackInfoInternal data)
	{
	}
}
