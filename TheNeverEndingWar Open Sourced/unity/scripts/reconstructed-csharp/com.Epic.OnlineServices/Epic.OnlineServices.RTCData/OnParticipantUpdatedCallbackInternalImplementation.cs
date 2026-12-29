using System;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x20001F2")]
internal static class OnParticipantUpdatedCallbackInternalImplementation
{
	[Token(Token = "0x400062D")]
	private static OnParticipantUpdatedCallbackInternal s_Delegate;

	[Token(Token = "0x170001C7")]
	public static OnParticipantUpdatedCallbackInternal Delegate
	{
		[Token(Token = "0x60009E4")]
		[Address(RVA = "0x1B63704", Offset = "0x1B5F704", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDCCE0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnParticipantUpdatedCallbackInternal result = (OnParticipantUpdatedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDCCF0]
				object obj5 = 0;
				object obj6 = default;
				OnParticipantUpdatedCallbackInternal onParticipantUpdatedCallbackInternal = new OnParticipantUpdatedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDCCE8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onParticipantUpdatedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnParticipantUpdatedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnParticipantUpdatedCallbackInternal))]
	[Token(Token = "0x60009E5")]
	[Address(RVA = "0x1B63654", Offset = "0x1B5F654", Length = "0xB0")]
	public static void EntryPoint(ref ParticipantUpdatedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDCCD8]
		object obj = 0;
		if (Helper.TryGetCallback<ParticipantUpdatedCallbackInfoInternal, System.__Canon, ParticipantUpdatedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
