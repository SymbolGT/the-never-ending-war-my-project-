using System;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000237")]
internal static class OnAudioBeforeRenderCallbackInternalImplementation
{
	[Token(Token = "0x40006DF")]
	private static OnAudioBeforeRenderCallbackInternal s_Delegate;

	[Token(Token = "0x17000219")]
	public static OnAudioBeforeRenderCallbackInternal Delegate
	{
		[Token(Token = "0x6000AE1")]
		[Address(RVA = "0x1B66768", Offset = "0x1B62768", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDCED0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnAudioBeforeRenderCallbackInternal result = (OnAudioBeforeRenderCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDCEE0]
				object obj5 = 0;
				object obj6 = default;
				OnAudioBeforeRenderCallbackInternal onAudioBeforeRenderCallbackInternal = new OnAudioBeforeRenderCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDCED8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onAudioBeforeRenderCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnAudioBeforeRenderCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnAudioBeforeRenderCallbackInternal))]
	[Token(Token = "0x6000AE2")]
	[Address(RVA = "0x1B666B4", Offset = "0x1B626B4", Length = "0xB4")]
	public static void EntryPoint(ref AudioBeforeRenderCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDCEC8]
		object obj = 0;
		// not recovered: Method not found @1ECF138
		object obj3 = default;
		object obj2 = obj3 & 1;
		if (obj2 != null)
		{
			// not recovered: Indirect call: [v57 @ stack_-28_v2+18] (should have been resolved before IL gen)
		}
	}
}
