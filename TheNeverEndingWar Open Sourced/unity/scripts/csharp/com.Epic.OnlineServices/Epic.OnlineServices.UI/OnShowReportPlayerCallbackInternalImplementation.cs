using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000091")]
internal static class OnShowReportPlayerCallbackInternalImplementation
{
	[Token(Token = "0x40002CA")]
	private static OnShowReportPlayerCallbackInternal s_Delegate;

	[Token(Token = "0x1700006C")]
	public static OnShowReportPlayerCallbackInternal Delegate
	{
		[Token(Token = "0x60004C5")]
		[Address(RVA = "0x1B4D40C", Offset = "0x1B4940C", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnShowReportPlayerCallbackInternal))]
	[Token(Token = "0x60004C6")]
	[Address(RVA = "0x1B4D35C", Offset = "0x1B4935C", Length = "0xB0")]
	public static void EntryPoint(ref OnShowReportPlayerCallbackInfoInternal data)
	{
	}
}
