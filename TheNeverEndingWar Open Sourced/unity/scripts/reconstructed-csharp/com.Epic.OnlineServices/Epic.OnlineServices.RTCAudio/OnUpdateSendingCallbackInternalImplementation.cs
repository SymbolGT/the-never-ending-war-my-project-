using System;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000270")]
internal static class OnUpdateSendingCallbackInternalImplementation
{
	[Token(Token = "0x400070E")]
	private static OnUpdateSendingCallbackInternal s_Delegate;

	[Token(Token = "0x1700023E")]
	public static OnUpdateSendingCallbackInternal Delegate
	{
		[Token(Token = "0x6000BAF")]
		[Address(RVA = "0x1B6B170", Offset = "0x1B67170", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDD1E0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnUpdateSendingCallbackInternal result = (OnUpdateSendingCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDD1F0]
				object obj5 = 0;
				object obj6 = default;
				OnUpdateSendingCallbackInternal onUpdateSendingCallbackInternal = new OnUpdateSendingCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDD1E8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onUpdateSendingCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnUpdateSendingCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnUpdateSendingCallbackInternal))]
	[Token(Token = "0x6000BB0")]
	[Address(RVA = "0x1B6B0C0", Offset = "0x1B670C0", Length = "0xB0")]
	public static void EntryPoint(ref UpdateSendingCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDD1D8]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<UpdateSendingCallbackInfoInternal, System.__Canon, UpdateSendingCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
