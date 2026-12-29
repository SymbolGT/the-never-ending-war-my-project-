using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000156")]
internal static class OnSessionInviteAcceptedCallbackInternalImplementation
{
	[Token(Token = "0x400048A")]
	private static OnSessionInviteAcceptedCallbackInternal s_Delegate;

	[Token(Token = "0x1700012E")]
	public static OnSessionInviteAcceptedCallbackInternal Delegate
	{
		[Token(Token = "0x60007A3")]
		[Address(RVA = "0x1B59400", Offset = "0x1B55400", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDC728]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnSessionInviteAcceptedCallbackInternal result = (OnSessionInviteAcceptedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDC738]
				object obj5 = 0;
				object obj6 = default;
				OnSessionInviteAcceptedCallbackInternal onSessionInviteAcceptedCallbackInternal = new OnSessionInviteAcceptedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDC730]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onSessionInviteAcceptedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnSessionInviteAcceptedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnSessionInviteAcceptedCallbackInternal))]
	[Token(Token = "0x60007A4")]
	[Address(RVA = "0x1B59350", Offset = "0x1B55350", Length = "0xB0")]
	public static void EntryPoint(ref SessionInviteAcceptedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDC720]
		object obj = 0;
		if (Helper.TryGetCallback<SessionInviteAcceptedCallbackInfoInternal, System.__Canon, SessionInviteAcceptedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
