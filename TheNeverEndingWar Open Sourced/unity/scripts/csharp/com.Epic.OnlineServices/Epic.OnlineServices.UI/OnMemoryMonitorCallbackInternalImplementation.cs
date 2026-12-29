using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x200007C")]
internal static class OnMemoryMonitorCallbackInternalImplementation
{
	[Token(Token = "0x40002AB")]
	private static OnMemoryMonitorCallbackInternal s_Delegate;

	[Token(Token = "0x1700005F")]
	public static OnMemoryMonitorCallbackInternal Delegate
	{
		[Token(Token = "0x600047F")]
		[Address(RVA = "0x1B4BB54", Offset = "0x1B47B54", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnMemoryMonitorCallbackInternal))]
	[Token(Token = "0x6000480")]
	[Address(RVA = "0x1B4BAA8", Offset = "0x1B47AA8", Length = "0xAC")]
	public static void EntryPoint(ref MemoryMonitorCallbackInfoInternal data)
	{
	}
}
