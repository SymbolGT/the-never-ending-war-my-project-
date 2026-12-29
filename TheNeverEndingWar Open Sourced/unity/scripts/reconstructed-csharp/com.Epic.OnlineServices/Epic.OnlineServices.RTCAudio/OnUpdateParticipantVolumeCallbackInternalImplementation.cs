using System;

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
			// not recovered: Unmanaged memory load: [3CDD150]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnUpdateParticipantVolumeCallbackInternal result = (OnUpdateParticipantVolumeCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDD160]
				object obj5 = 0;
				object obj6 = default;
				OnUpdateParticipantVolumeCallbackInternal onUpdateParticipantVolumeCallbackInternal = new OnUpdateParticipantVolumeCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDD158]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onUpdateParticipantVolumeCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnUpdateParticipantVolumeCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnUpdateParticipantVolumeCallbackInternal))]
	[Token(Token = "0x6000B92")]
	[Address(RVA = "0x1B6A32C", Offset = "0x1B6632C", Length = "0xB4")]
	public static void EntryPoint(ref UpdateParticipantVolumeCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDD148]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<UpdateParticipantVolumeCallbackInfoInternal, System.__Canon, UpdateParticipantVolumeCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
