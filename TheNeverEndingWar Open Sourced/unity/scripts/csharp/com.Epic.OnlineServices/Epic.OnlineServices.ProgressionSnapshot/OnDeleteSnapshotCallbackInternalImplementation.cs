using Cpp2ILInjected;

namespace Epic.OnlineServices.ProgressionSnapshot;

[Token(Token = "0x200030A")]
internal static class OnDeleteSnapshotCallbackInternalImplementation
{
	[Token(Token = "0x40008E9")]
	private static OnDeleteSnapshotCallbackInternal s_Delegate;

	[Token(Token = "0x17000305")]
	public static OnDeleteSnapshotCallbackInternal Delegate
	{
		[Token(Token = "0x6000E45")]
		[Address(RVA = "0x1B762D4", Offset = "0x1B722D4", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnDeleteSnapshotCallbackInternal))]
	[Token(Token = "0x6000E46")]
	[Address(RVA = "0x1B76220", Offset = "0x1B72220", Length = "0xB4")]
	public static void EntryPoint(ref DeleteSnapshotCallbackInfoInternal data)
	{
	}
}
