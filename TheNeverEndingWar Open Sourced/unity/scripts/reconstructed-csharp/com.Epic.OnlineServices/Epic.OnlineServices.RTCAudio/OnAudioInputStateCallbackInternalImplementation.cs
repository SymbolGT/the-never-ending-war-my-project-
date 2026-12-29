using System;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000240")]
internal static class OnAudioInputStateCallbackInternalImplementation
{
	[Token(Token = "0x40006E2")]
	private static OnAudioInputStateCallbackInternal s_Delegate;

	[Token(Token = "0x1700021C")]
	public static OnAudioInputStateCallbackInternal Delegate
	{
		[Token(Token = "0x6000AFF")]
		[Address(RVA = "0x1B674F0", Offset = "0x1B634F0", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDCF60]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnAudioInputStateCallbackInternal result = (OnAudioInputStateCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDCF70]
				object obj5 = 0;
				object obj6 = default;
				OnAudioInputStateCallbackInternal onAudioInputStateCallbackInternal = new OnAudioInputStateCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDCF68]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onAudioInputStateCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnAudioInputStateCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnAudioInputStateCallbackInternal))]
	[Token(Token = "0x6000B00")]
	[Address(RVA = "0x1B67440", Offset = "0x1B63440", Length = "0xB0")]
	public static void EntryPoint(ref AudioInputStateCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDCF58]
		object obj = 0;
		if (Helper.TryGetCallback<AudioInputStateCallbackInfoInternal, System.__Canon, AudioInputStateCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
