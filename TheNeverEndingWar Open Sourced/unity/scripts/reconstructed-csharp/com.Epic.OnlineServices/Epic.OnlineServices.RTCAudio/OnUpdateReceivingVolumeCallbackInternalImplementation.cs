using System;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200026D")]
internal static class OnUpdateReceivingVolumeCallbackInternalImplementation
{
	[Token(Token = "0x400070D")]
	private static OnUpdateReceivingVolumeCallbackInternal s_Delegate;

	[Token(Token = "0x1700023D")]
	public static OnUpdateReceivingVolumeCallbackInternal Delegate
	{
		[Token(Token = "0x6000BA5")]
		[Address(RVA = "0x1B6ACEC", Offset = "0x1B66CEC", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDD1B0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnUpdateReceivingVolumeCallbackInternal result = (OnUpdateReceivingVolumeCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDD1C0]
				object obj5 = 0;
				object obj6 = default;
				OnUpdateReceivingVolumeCallbackInternal onUpdateReceivingVolumeCallbackInternal = new OnUpdateReceivingVolumeCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDD1B8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onUpdateReceivingVolumeCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnUpdateReceivingVolumeCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnUpdateReceivingVolumeCallbackInternal))]
	[Token(Token = "0x6000BA6")]
	[Address(RVA = "0x1B6AC3C", Offset = "0x1B66C3C", Length = "0xB0")]
	public static void EntryPoint(ref UpdateReceivingVolumeCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDD1A8]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<UpdateReceivingVolumeCallbackInfoInternal, System.__Canon, UpdateReceivingVolumeCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
