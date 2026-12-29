using System;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200026A")]
internal static class OnUpdateReceivingCallbackInternalImplementation
{
	[Token(Token = "0x400070C")]
	private static OnUpdateReceivingCallbackInternal s_Delegate;

	[Token(Token = "0x1700023C")]
	public static OnUpdateReceivingCallbackInternal Delegate
	{
		[Token(Token = "0x6000B9B")]
		[Address(RVA = "0x1B6A868", Offset = "0x1B66868", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDD180]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnUpdateReceivingCallbackInternal result = (OnUpdateReceivingCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDD190]
				object obj5 = 0;
				object obj6 = default;
				OnUpdateReceivingCallbackInternal onUpdateReceivingCallbackInternal = new OnUpdateReceivingCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDD188]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onUpdateReceivingCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnUpdateReceivingCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnUpdateReceivingCallbackInternal))]
	[Token(Token = "0x6000B9C")]
	[Address(RVA = "0x1B6A7B4", Offset = "0x1B667B4", Length = "0xB4")]
	public static void EntryPoint(ref UpdateReceivingCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDD178]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<UpdateReceivingCallbackInfoInternal, System.__Canon, UpdateReceivingCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
