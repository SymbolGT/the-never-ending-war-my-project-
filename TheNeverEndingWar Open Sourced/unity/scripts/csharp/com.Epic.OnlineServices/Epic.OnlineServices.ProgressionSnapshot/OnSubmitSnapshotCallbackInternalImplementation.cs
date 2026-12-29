using Cpp2ILInjected;

namespace Epic.OnlineServices.ProgressionSnapshot;

[Token(Token = "0x200030D")]
internal static class OnSubmitSnapshotCallbackInternalImplementation
{
	[Token(Token = "0x40008EA")]
	private static OnSubmitSnapshotCallbackInternal s_Delegate;

	[Token(Token = "0x17000306")]
	public static OnSubmitSnapshotCallbackInternal Delegate
	{
		[Token(Token = "0x6000E4F")]
		[Address(RVA = "0x1B76754", Offset = "0x1B72754", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnSubmitSnapshotCallbackInternal))]
	[Token(Token = "0x6000E50")]
	[Address(RVA = "0x1B766A8", Offset = "0x1B726A8", Length = "0xAC")]
	public static void EntryPoint(ref SubmitSnapshotCallbackInfoInternal data)
	{
	}
}
