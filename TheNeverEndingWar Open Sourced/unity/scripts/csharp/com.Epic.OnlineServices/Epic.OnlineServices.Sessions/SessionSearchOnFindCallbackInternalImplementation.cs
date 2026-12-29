using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001AE")]
internal static class SessionSearchOnFindCallbackInternalImplementation
{
	[Token(Token = "0x4000548")]
	private static SessionSearchOnFindCallbackInternal s_Delegate;

	[Token(Token = "0x17000183")]
	public static SessionSearchOnFindCallbackInternal Delegate
	{
		[Token(Token = "0x60008D8")]
		[Address(RVA = "0x1B5D288", Offset = "0x1B59288", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(SessionSearchOnFindCallbackInternal))]
	[Token(Token = "0x60008D9")]
	[Address(RVA = "0x1B5DDD0", Offset = "0x1B59DD0", Length = "0xAC")]
	public static void EntryPoint(ref SessionSearchFindCallbackInfoInternal data)
	{
	}
}
