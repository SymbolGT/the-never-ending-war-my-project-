using System;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000273")]
internal static class OnUpdateSendingVolumeCallbackInternalImplementation
{
	[Token(Token = "0x400070F")]
	private static OnUpdateSendingVolumeCallbackInternal s_Delegate;

	[Token(Token = "0x1700023F")]
	public static OnUpdateSendingVolumeCallbackInternal Delegate
	{
		[Token(Token = "0x6000BB9")]
		[Address(RVA = "0x1B6B5F4", Offset = "0x1B675F4", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDD210]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnUpdateSendingVolumeCallbackInternal result = (OnUpdateSendingVolumeCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDD220]
				object obj5 = 0;
				object obj6 = default;
				OnUpdateSendingVolumeCallbackInternal onUpdateSendingVolumeCallbackInternal = new OnUpdateSendingVolumeCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDD218]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onUpdateSendingVolumeCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnUpdateSendingVolumeCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnUpdateSendingVolumeCallbackInternal))]
	[Token(Token = "0x6000BBA")]
	[Address(RVA = "0x1B6B544", Offset = "0x1B67544", Length = "0xB0")]
	public static void EntryPoint(ref UpdateSendingVolumeCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDD208]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<UpdateSendingVolumeCallbackInfoInternal, System.__Canon, UpdateSendingVolumeCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
