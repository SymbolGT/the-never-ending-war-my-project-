using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000C2")]
internal static class OnFileTransferProgressCallbackInternalImplementation
{
	[Token(Token = "0x4000367")]
	private static OnFileTransferProgressCallbackInternal s_Delegate;

	[Token(Token = "0x170000AC")]
	public static OnFileTransferProgressCallbackInternal Delegate
	{
		[Token(Token = "0x600059B")]
		[Address(RVA = "0x1B50600", Offset = "0x1B4C600", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnFileTransferProgressCallbackInternal))]
	[Token(Token = "0x600059C")]
	[Address(RVA = "0x1B50550", Offset = "0x1B4C550", Length = "0xB0")]
	public static void EntryPoint(ref FileTransferProgressCallbackInfoInternal data)
	{
	}
}
