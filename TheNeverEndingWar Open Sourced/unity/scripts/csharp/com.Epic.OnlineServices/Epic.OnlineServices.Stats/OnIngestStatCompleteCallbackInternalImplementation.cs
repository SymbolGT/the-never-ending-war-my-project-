using Cpp2ILInjected;

namespace Epic.OnlineServices.Stats;

[Token(Token = "0x20000EE")]
internal static class OnIngestStatCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40003DB")]
	private static OnIngestStatCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x170000DE")]
	public static OnIngestStatCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6000650")]
		[Address(RVA = "0x1B53720", Offset = "0x1B4F720", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnIngestStatCompleteCallbackInternal))]
	[Token(Token = "0x6000651")]
	[Address(RVA = "0x1B53670", Offset = "0x1B4F670", Length = "0xB0")]
	public static void EntryPoint(ref IngestStatCompleteCallbackInfoInternal data)
	{
	}
}
