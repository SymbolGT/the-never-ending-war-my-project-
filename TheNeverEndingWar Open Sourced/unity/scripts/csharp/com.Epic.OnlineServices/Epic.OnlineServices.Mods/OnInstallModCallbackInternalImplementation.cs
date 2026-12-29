using Cpp2ILInjected;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003B4")]
internal static class OnInstallModCallbackInternalImplementation
{
	[Token(Token = "0x4000A9B")]
	private static OnInstallModCallbackInternal s_Delegate;

	[Token(Token = "0x170003B8")]
	public static OnInstallModCallbackInternal Delegate
	{
		[Token(Token = "0x60010D8")]
		[Address(RVA = "0x1B812E8", Offset = "0x1B7D2E8", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnInstallModCallbackInternal))]
	[Token(Token = "0x60010D9")]
	[Address(RVA = "0x1B8207C", Offset = "0x1B7E07C", Length = "0xB4")]
	public static void EntryPoint(ref InstallModCallbackInfoInternal data)
	{
	}
}
