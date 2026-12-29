using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000267")]
internal static class OnUpdateParticipantVolumeCallbackInternalImplementation
{
	[Token(Token = "0x400070B")]
	private static OnUpdateParticipantVolumeCallbackInternal s_Delegate;

	[Token(Token = "0x1700023B")]
	public static OnUpdateParticipantVolumeCallbackInternal Delegate
	{
		[Token(Token = "0x6000B91")]
		[Address(RVA = "0x1B6A3E0", Offset = "0x1B663E0", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnUpdateParticipantVolumeCallbackInternal))]
	[Token(Token = "0x6000B92")]
	[Address(RVA = "0x1B6A32C", Offset = "0x1B6632C", Length = "0xB4")]
	public static void EntryPoint(ref UpdateParticipantVolumeCallbackInfoInternal data)
	{
	}
}
