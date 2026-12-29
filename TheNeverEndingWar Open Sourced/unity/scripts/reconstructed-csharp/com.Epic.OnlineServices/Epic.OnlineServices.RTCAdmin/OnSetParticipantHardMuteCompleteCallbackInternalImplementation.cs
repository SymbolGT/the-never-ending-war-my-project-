using System;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002B6")]
internal static class OnSetParticipantHardMuteCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40007F9")]
	private static OnSetParticipantHardMuteCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x17000299")]
	public static OnSetParticipantHardMuteCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6000CE0")]
		[Address(RVA = "0x1B70720", Offset = "0x1B6C720", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDD4C0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnSetParticipantHardMuteCompleteCallbackInternal result = (OnSetParticipantHardMuteCompleteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDD4D0]
				object obj5 = 0;
				object obj6 = default;
				OnSetParticipantHardMuteCompleteCallbackInternal onSetParticipantHardMuteCompleteCallbackInternal = new OnSetParticipantHardMuteCompleteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDD4C8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onSetParticipantHardMuteCompleteCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnSetParticipantHardMuteCompleteCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnSetParticipantHardMuteCompleteCallbackInternal))]
	[Token(Token = "0x6000CE1")]
	[Address(RVA = "0x1B70674", Offset = "0x1B6C674", Length = "0xAC")]
	public static void EntryPoint(ref SetParticipantHardMuteCompleteCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDD4B8]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<SetParticipantHardMuteCompleteCallbackInfoInternal, System.__Canon, SetParticipantHardMuteCompleteCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v54 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
