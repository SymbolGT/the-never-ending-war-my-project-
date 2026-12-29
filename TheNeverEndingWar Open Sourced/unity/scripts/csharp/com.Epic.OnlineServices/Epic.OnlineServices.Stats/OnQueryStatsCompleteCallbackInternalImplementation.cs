using Cpp2ILInjected;

namespace Epic.OnlineServices.Stats;

[Token(Token = "0x20000F1")]
internal static class OnQueryStatsCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40003DC")]
	private static OnQueryStatsCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x170000DF")]
	public static OnQueryStatsCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x600065A")]
		[Address(RVA = "0x1B53BA4", Offset = "0x1B4FBA4", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryStatsCompleteCallbackInternal))]
	[Token(Token = "0x600065B")]
	[Address(RVA = "0x1B53AF4", Offset = "0x1B4FAF4", Length = "0xB0")]
	public static void EntryPoint(ref OnQueryStatsCompleteCallbackInfoInternal data)
	{
	}
}
