using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006CD")]
internal static class OnQueryExternalAccountMappingsCallbackInternalImplementation
{
	[Token(Token = "0x400123F")]
	private static OnQueryExternalAccountMappingsCallbackInternal s_Delegate;

	[Token(Token = "0x170006DF")]
	public static OnQueryExternalAccountMappingsCallbackInternal Delegate
	{
		[Token(Token = "0x6001C7A")]
		[Address(RVA = "0x1BB4E9C", Offset = "0x1BB0E9C", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryExternalAccountMappingsCallbackInternal))]
	[Token(Token = "0x6001C7B")]
	[Address(RVA = "0x1BB4DE8", Offset = "0x1BB0DE8", Length = "0xB4")]
	public static void EntryPoint(ref QueryExternalAccountMappingsCallbackInfoInternal data)
	{
	}
}
