using Cpp2ILInjected;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003BA")]
internal static class OnUpdateModCallbackInternalImplementation
{
	[Token(Token = "0x4000A9D")]
	private static OnUpdateModCallbackInternal s_Delegate;

	[Token(Token = "0x170003BA")]
	public static OnUpdateModCallbackInternal Delegate
	{
		[Token(Token = "0x60010EC")]
		[Address(RVA = "0x1B818D8", Offset = "0x1B7D8D8", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnUpdateModCallbackInternal))]
	[Token(Token = "0x60010ED")]
	[Address(RVA = "0x1B82824", Offset = "0x1B7E824", Length = "0xB4")]
	public static void EntryPoint(ref UpdateModCallbackInfoInternal data)
	{
	}
}
