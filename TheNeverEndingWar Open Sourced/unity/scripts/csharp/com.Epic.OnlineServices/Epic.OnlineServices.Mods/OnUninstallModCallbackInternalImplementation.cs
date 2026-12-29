using Cpp2ILInjected;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003B7")]
internal static class OnUninstallModCallbackInternalImplementation
{
	[Token(Token = "0x4000A9C")]
	private static OnUninstallModCallbackInternal s_Delegate;

	[Token(Token = "0x170003B9")]
	public static OnUninstallModCallbackInternal Delegate
	{
		[Token(Token = "0x60010E2")]
		[Address(RVA = "0x1B815E0", Offset = "0x1B7D5E0", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnUninstallModCallbackInternal))]
	[Token(Token = "0x60010E3")]
	[Address(RVA = "0x1B82450", Offset = "0x1B7E450", Length = "0xB4")]
	public static void EntryPoint(ref UninstallModCallbackInfoInternal data)
	{
	}
}
