using System;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200023D")]
internal static class OnAudioDevicesChangedCallbackInternalImplementation
{
	[Token(Token = "0x40006E1")]
	private static OnAudioDevicesChangedCallbackInternal s_Delegate;

	[Token(Token = "0x1700021B")]
	public static OnAudioDevicesChangedCallbackInternal Delegate
	{
		[Token(Token = "0x6000AF5")]
		[Address(RVA = "0x1B6706C", Offset = "0x1B6306C", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDCF30]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnAudioDevicesChangedCallbackInternal result = (OnAudioDevicesChangedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDCF40]
				object obj5 = 0;
				object obj6 = default;
				OnAudioDevicesChangedCallbackInternal onAudioDevicesChangedCallbackInternal = new OnAudioDevicesChangedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDCF38]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onAudioDevicesChangedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnAudioDevicesChangedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnAudioDevicesChangedCallbackInternal))]
	[Token(Token = "0x6000AF6")]
	[Address(RVA = "0x1B66FC4", Offset = "0x1B62FC4", Length = "0xA8")]
	public static void EntryPoint(ref AudioDevicesChangedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDCF28]
		object obj = 0;
		if (Helper.TryGetCallback<AudioDevicesChangedCallbackInfoInternal, System.__Canon, AudioDevicesChangedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v53 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
