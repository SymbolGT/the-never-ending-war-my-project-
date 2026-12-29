using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200024E")]
internal static class OnQueryOutputDevicesInformationCallbackInternalImplementation
{
	[Token(Token = "0x40006EA")]
	private static OnQueryOutputDevicesInformationCallbackInternal s_Delegate;

	[Token(Token = "0x17000223")]
	public static OnQueryOutputDevicesInformationCallbackInternal Delegate
	{
		[Token(Token = "0x6000B2F")]
		[Address(RVA = "0x1B687D8", Offset = "0x1B647D8", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryOutputDevicesInformationCallbackInternal))]
	[Token(Token = "0x6000B30")]
	[Address(RVA = "0x1B6872C", Offset = "0x1B6472C", Length = "0xAC")]
	public static void EntryPoint(ref OnQueryOutputDevicesInformationCallbackInfoInternal data)
	{
	}
}
