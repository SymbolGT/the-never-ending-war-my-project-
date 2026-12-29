using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000249")]
internal static class OnQueryInputDevicesInformationCallbackInternalImplementation
{
	[Token(Token = "0x40006E5")]
	private static OnQueryInputDevicesInformationCallbackInternal s_Delegate;

	[Token(Token = "0x1700021F")]
	public static OnQueryInputDevicesInformationCallbackInternal Delegate
	{
		[Token(Token = "0x6000B1D")]
		[Address(RVA = "0x1B68278", Offset = "0x1B64278", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryInputDevicesInformationCallbackInternal))]
	[Token(Token = "0x6000B1E")]
	[Address(RVA = "0x1B681CC", Offset = "0x1B641CC", Length = "0xAC")]
	public static void EntryPoint(ref OnQueryInputDevicesInformationCallbackInfoInternal data)
	{
	}
}
