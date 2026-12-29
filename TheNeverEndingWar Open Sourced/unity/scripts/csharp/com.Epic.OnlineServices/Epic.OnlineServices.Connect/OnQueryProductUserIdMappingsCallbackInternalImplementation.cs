using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006D0")]
internal static class OnQueryProductUserIdMappingsCallbackInternalImplementation
{
	[Token(Token = "0x4001240")]
	private static OnQueryProductUserIdMappingsCallbackInternal s_Delegate;

	[Token(Token = "0x170006E0")]
	public static OnQueryProductUserIdMappingsCallbackInternal Delegate
	{
		[Token(Token = "0x6001C84")]
		[Address(RVA = "0x1BB5324", Offset = "0x1BB1324", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryProductUserIdMappingsCallbackInternal))]
	[Token(Token = "0x6001C85")]
	[Address(RVA = "0x1BB5270", Offset = "0x1BB1270", Length = "0xB4")]
	public static void EntryPoint(ref QueryProductUserIdMappingsCallbackInfoInternal data)
	{
	}
}
