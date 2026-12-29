using System;

namespace Epic.OnlineServices.Reports;

[Token(Token = "0x20001E0")]
internal static class OnSendPlayerBehaviorReportCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40005FB")]
	private static OnSendPlayerBehaviorReportCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x170001B3")]
	public static OnSendPlayerBehaviorReportCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x600099F")]
		[Address(RVA = "0x1B62634", Offset = "0x1B5E634", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDCC38]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnSendPlayerBehaviorReportCompleteCallbackInternal result = (OnSendPlayerBehaviorReportCompleteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDCC48]
				object obj5 = 0;
				object obj6 = default;
				OnSendPlayerBehaviorReportCompleteCallbackInternal onSendPlayerBehaviorReportCompleteCallbackInternal = new OnSendPlayerBehaviorReportCompleteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDCC40]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onSendPlayerBehaviorReportCompleteCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnSendPlayerBehaviorReportCompleteCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnSendPlayerBehaviorReportCompleteCallbackInternal))]
	[Token(Token = "0x60009A0")]
	[Address(RVA = "0x1B62588", Offset = "0x1B5E588", Length = "0xAC")]
	public static void EntryPoint(ref SendPlayerBehaviorReportCompleteCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDCC30]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<SendPlayerBehaviorReportCompleteCallbackInfoInternal, System.__Canon, SendPlayerBehaviorReportCompleteCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v54 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
