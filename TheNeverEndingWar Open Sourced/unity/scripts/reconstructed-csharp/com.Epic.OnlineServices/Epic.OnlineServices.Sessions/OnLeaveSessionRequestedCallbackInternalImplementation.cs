using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000144")]
internal static class OnLeaveSessionRequestedCallbackInternalImplementation
{
	[Token(Token = "0x4000484")]
	private static OnLeaveSessionRequestedCallbackInternal s_Delegate;

	[Token(Token = "0x17000128")]
	public static OnLeaveSessionRequestedCallbackInternal Delegate
	{
		[Token(Token = "0x6000767")]
		[Address(RVA = "0x1B578E8", Offset = "0x1B538E8", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDC608]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnLeaveSessionRequestedCallbackInternal result = (OnLeaveSessionRequestedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDC618]
				object obj5 = 0;
				object obj6 = default;
				OnLeaveSessionRequestedCallbackInternal onLeaveSessionRequestedCallbackInternal = new OnLeaveSessionRequestedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDC610]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onLeaveSessionRequestedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnLeaveSessionRequestedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnLeaveSessionRequestedCallbackInternal))]
	[Token(Token = "0x6000768")]
	[Address(RVA = "0x1B57834", Offset = "0x1B53834", Length = "0xB4")]
	public static void EntryPoint(ref LeaveSessionRequestedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDC600]
		object obj = 0;
		if (Helper.TryGetCallback<LeaveSessionRequestedCallbackInfoInternal, System.__Canon, LeaveSessionRequestedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
