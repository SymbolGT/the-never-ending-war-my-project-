using System;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002E7")]
internal static class OnParticipantStatusChangedCallbackInternalImplementation
{
	[Token(Token = "0x4000889")]
	private static OnParticipantStatusChangedCallbackInternal s_Delegate;

	[Token(Token = "0x170002DD")]
	public static OnParticipantStatusChangedCallbackInternal Delegate
	{
		[Token(Token = "0x6000DB6")]
		[Address(RVA = "0x1B738DC", Offset = "0x1B6F8DC", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDD6C8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnParticipantStatusChangedCallbackInternal result = (OnParticipantStatusChangedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDD6D8]
				object obj5 = 0;
				object obj6 = default;
				OnParticipantStatusChangedCallbackInternal onParticipantStatusChangedCallbackInternal = new OnParticipantStatusChangedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDD6D0]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onParticipantStatusChangedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnParticipantStatusChangedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnParticipantStatusChangedCallbackInternal))]
	[Token(Token = "0x6000DB7")]
	[Address(RVA = "0x1B73828", Offset = "0x1B6F828", Length = "0xB4")]
	public static void EntryPoint(ref ParticipantStatusChangedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDD6C0]
		object obj = 0;
		if (Helper.TryGetCallback<ParticipantStatusChangedCallbackInfoInternal, System.__Canon, ParticipantStatusChangedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v57 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
