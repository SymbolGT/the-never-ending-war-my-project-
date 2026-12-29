using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000CE")]
internal static class OnReadFileDataCallbackInternalImplementation
{
	[Token(Token = "0x400036B")]
	private static OnReadFileDataCallbackInternal s_Delegate;

	[Token(Token = "0x170000B0")]
	public static OnReadFileDataCallbackInternal Delegate
	{
		[Token(Token = "0x60005C3")]
		[Address(RVA = "0x1B51838", Offset = "0x1B4D838", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnReadFileDataCallbackInternal))]
	[Token(Token = "0x60005C4")]
	[Address(RVA = "0x1B5177C", Offset = "0x1B4D77C", Length = "0xBC")]
	public static ReadResult EntryPoint(ref ReadFileDataCallbackInfoInternal data)
	{
		return (ReadResult)0;
	}
}
