using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000074")]
internal static class OnDisplaySettingsUpdatedCallbackInternalImplementation
{
	[Token(Token = "0x40002A3")]
	private static OnDisplaySettingsUpdatedCallbackInternal s_Delegate;

	[Token(Token = "0x17000059")]
	public static OnDisplaySettingsUpdatedCallbackInternal Delegate
	{
		[Token(Token = "0x6000461")]
		[Address(RVA = "0x1B4B148", Offset = "0x1B47148", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnDisplaySettingsUpdatedCallbackInternal))]
	[Token(Token = "0x6000462")]
	[Address(RVA = "0x1B4B09C", Offset = "0x1B4709C", Length = "0xAC")]
	public static void EntryPoint(ref OnDisplaySettingsUpdatedCallbackInfoInternal data)
	{
	}
}
