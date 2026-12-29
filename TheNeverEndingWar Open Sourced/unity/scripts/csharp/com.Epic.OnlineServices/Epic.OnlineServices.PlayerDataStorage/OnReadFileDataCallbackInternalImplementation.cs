using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000380")]
internal static class OnReadFileDataCallbackInternalImplementation
{
	[Token(Token = "0x40009EA")]
	private static OnReadFileDataCallbackInternal s_Delegate;

	[Token(Token = "0x17000370")]
	public static OnReadFileDataCallbackInternal Delegate
	{
		[Token(Token = "0x6000FED")]
		[Address(RVA = "0x1B7DAE8", Offset = "0x1B79AE8", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnReadFileDataCallbackInternal))]
	[Token(Token = "0x6000FEE")]
	[Address(RVA = "0x1B7DA2C", Offset = "0x1B79A2C", Length = "0xBC")]
	public static ReadResult EntryPoint(ref ReadFileDataCallbackInfoInternal data)
	{
		return (ReadResult)0;
	}
}
