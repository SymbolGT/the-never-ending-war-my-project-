using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000374")]
internal static class OnFileTransferProgressCallbackInternalImplementation
{
	[Token(Token = "0x40009E6")]
	private static OnFileTransferProgressCallbackInternal s_Delegate;

	[Token(Token = "0x1700036C")]
	public static OnFileTransferProgressCallbackInternal Delegate
	{
		[Token(Token = "0x6000FC5")]
		[Address(RVA = "0x1B7C8B0", Offset = "0x1B788B0", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnFileTransferProgressCallbackInternal))]
	[Token(Token = "0x6000FC6")]
	[Address(RVA = "0x1B7C800", Offset = "0x1B78800", Length = "0xB0")]
	public static void EntryPoint(ref FileTransferProgressCallbackInfoInternal data)
	{
	}
}
