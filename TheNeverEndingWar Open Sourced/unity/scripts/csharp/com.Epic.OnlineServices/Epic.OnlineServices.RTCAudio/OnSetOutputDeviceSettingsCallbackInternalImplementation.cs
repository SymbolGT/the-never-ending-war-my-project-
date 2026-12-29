using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200025D")]
internal static class OnSetOutputDeviceSettingsCallbackInternalImplementation
{
	[Token(Token = "0x40006FD")]
	private static OnSetOutputDeviceSettingsCallbackInternal s_Delegate;

	[Token(Token = "0x17000231")]
	public static OnSetOutputDeviceSettingsCallbackInternal Delegate
	{
		[Token(Token = "0x6000B69")]
		[Address(RVA = "0x1B69890", Offset = "0x1B65890", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnSetOutputDeviceSettingsCallbackInternal))]
	[Token(Token = "0x6000B6A")]
	[Address(RVA = "0x1B697DC", Offset = "0x1B657DC", Length = "0xB4")]
	public static void EntryPoint(ref OnSetOutputDeviceSettingsCallbackInfoInternal data)
	{
	}
}
