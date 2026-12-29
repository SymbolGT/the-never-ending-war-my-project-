using System;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x20001F8")]
internal static class OnUpdateSendingCallbackInternalImplementation
{
	[Token(Token = "0x400062F")]
	private static OnUpdateSendingCallbackInternal s_Delegate;

	[Token(Token = "0x170001C9")]
	public static OnUpdateSendingCallbackInternal Delegate
	{
		[Token(Token = "0x60009F8")]
		[Address(RVA = "0x1B64010", Offset = "0x1B60010", Length = "0xB4")]
		get
		{
			// not recovered: Method not found @3AE3A78
			OnUpdateSendingCallbackInternal result = default;
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnUpdateSendingCallbackInternal))]
	[Token(Token = "0x60009F9")]
	[Address(RVA = "0x1B63F60", Offset = "0x1B5FF60", Length = "0xB0")]
	public static void EntryPoint(ref UpdateSendingCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDCD38]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<UpdateSendingCallbackInfoInternal, System.__Canon, UpdateSendingCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
