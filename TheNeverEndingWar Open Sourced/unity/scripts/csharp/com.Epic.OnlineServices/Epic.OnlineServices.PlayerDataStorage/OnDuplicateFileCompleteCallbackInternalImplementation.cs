using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000371")]
internal static class OnDuplicateFileCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40009E5")]
	private static OnDuplicateFileCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x1700036B")]
	public static OnDuplicateFileCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6000FBB")]
		[Address(RVA = "0x1B7C42C", Offset = "0x1B7842C", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnDuplicateFileCompleteCallbackInternal))]
	[Token(Token = "0x6000FBC")]
	[Address(RVA = "0x1B7C378", Offset = "0x1B78378", Length = "0xB4")]
	public static void EntryPoint(ref DuplicateFileCallbackInfoInternal data)
	{
	}
}
