using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200026D")]
internal static class OnUpdateReceivingVolumeCallbackInternalImplementation
{
	[Token(Token = "0x400070D")]
	private static OnUpdateReceivingVolumeCallbackInternal s_Delegate;

	[Token(Token = "0x1700023D")]
	public static OnUpdateReceivingVolumeCallbackInternal Delegate
	{
		[Token(Token = "0x6000BA5")]
		[Address(RVA = "0x1B6ACEC", Offset = "0x1B66CEC", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnUpdateReceivingVolumeCallbackInternal))]
	[Token(Token = "0x6000BA6")]
	[Address(RVA = "0x1B6AC3C", Offset = "0x1B66C3C", Length = "0xB0")]
	public static void EntryPoint(ref UpdateReceivingVolumeCallbackInfoInternal data)
	{
	}
}
