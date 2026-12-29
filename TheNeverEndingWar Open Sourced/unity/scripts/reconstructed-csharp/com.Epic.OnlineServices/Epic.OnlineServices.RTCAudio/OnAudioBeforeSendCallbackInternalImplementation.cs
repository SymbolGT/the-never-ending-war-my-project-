using System;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200023A")]
internal static class OnAudioBeforeSendCallbackInternalImplementation
{
	[Token(Token = "0x40006E0")]
	private static OnAudioBeforeSendCallbackInternal s_Delegate;

	[Token(Token = "0x1700021A")]
	public static OnAudioBeforeSendCallbackInternal Delegate
	{
		[Token(Token = "0x6000AEB")]
		[Address(RVA = "0x1B66BF0", Offset = "0x1B62BF0", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDCF00]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnAudioBeforeSendCallbackInternal result = (OnAudioBeforeSendCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDCF10]
				object obj5 = 0;
				object obj6 = default;
				OnAudioBeforeSendCallbackInternal onAudioBeforeSendCallbackInternal = new OnAudioBeforeSendCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDCF08]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onAudioBeforeSendCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnAudioBeforeSendCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnAudioBeforeSendCallbackInternal))]
	[Token(Token = "0x6000AEC")]
	[Address(RVA = "0x1B66B3C", Offset = "0x1B62B3C", Length = "0xB4")]
	public static void EntryPoint(ref AudioBeforeSendCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDCEF8]
		object obj = 0;
		if (Helper.TryGetCallback<AudioBeforeSendCallbackInfoInternal, System.__Canon, AudioBeforeSendCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
