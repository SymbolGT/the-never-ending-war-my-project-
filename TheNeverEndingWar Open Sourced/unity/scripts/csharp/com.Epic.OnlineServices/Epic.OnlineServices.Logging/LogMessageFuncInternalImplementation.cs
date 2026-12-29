using Cpp2ILInjected;

namespace Epic.OnlineServices.Logging;

[Token(Token = "0x20003D4")]
internal static class LogMessageFuncInternalImplementation
{
	[Token(Token = "0x4000B0D")]
	private static LogMessageFuncInternal s_Delegate;

	[Token(Token = "0x170003D8")]
	public static LogMessageFuncInternal Delegate
	{
		[Token(Token = "0x6001149")]
		[Address(RVA = "0x1B83CC8", Offset = "0x1B7FCC8", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(LogMessageFuncInternal))]
	[Token(Token = "0x600114A")]
	[Address(RVA = "0x1B83BF4", Offset = "0x1B7FBF4", Length = "0xD4")]
	public static void EntryPoint(ref LogMessageInternal message)
	{
	}
}
