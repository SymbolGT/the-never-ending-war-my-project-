using System;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000243")]
internal static class OnAudioOutputStateCallbackInternalImplementation
{
	[Token(Token = "0x40006E3")]
	private static OnAudioOutputStateCallbackInternal s_Delegate;

	[Token(Token = "0x1700021D")]
	public static OnAudioOutputStateCallbackInternal Delegate
	{
		[Token(Token = "0x6000B09")]
		[Address(RVA = "0x1B67974", Offset = "0x1B63974", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDCF90]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnAudioOutputStateCallbackInternal result = (OnAudioOutputStateCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDCFA0]
				object obj5 = 0;
				object obj6 = default;
				OnAudioOutputStateCallbackInternal onAudioOutputStateCallbackInternal = new OnAudioOutputStateCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDCF98]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onAudioOutputStateCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnAudioOutputStateCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnAudioOutputStateCallbackInternal))]
	[Token(Token = "0x6000B0A")]
	[Address(RVA = "0x1B678C4", Offset = "0x1B638C4", Length = "0xB0")]
	public static void EntryPoint(ref AudioOutputStateCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDCF88]
		object obj = 0;
		if (Helper.TryGetCallback<AudioOutputStateCallbackInfoInternal, System.__Canon, AudioOutputStateCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
