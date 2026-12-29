using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000258")]
internal static class OnSetInputDeviceSettingsCallbackInternalImplementation
{
	[Token(Token = "0x40006F6")]
	private static OnSetInputDeviceSettingsCallbackInternal s_Delegate;

	[Token(Token = "0x1700022C")]
	public static OnSetInputDeviceSettingsCallbackInternal Delegate
	{
		[Token(Token = "0x6000B55")]
		[Address(RVA = "0x1B692E8", Offset = "0x1B652E8", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnSetInputDeviceSettingsCallbackInternal))]
	[Token(Token = "0x6000B56")]
	[Address(RVA = "0x1B69234", Offset = "0x1B65234", Length = "0xB4")]
	public static void EntryPoint(ref OnSetInputDeviceSettingsCallbackInfoInternal data)
	{
	}
}
