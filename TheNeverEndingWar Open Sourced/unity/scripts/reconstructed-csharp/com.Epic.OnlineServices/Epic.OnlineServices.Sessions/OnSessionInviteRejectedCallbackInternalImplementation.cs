using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200015C")]
internal static class OnSessionInviteRejectedCallbackInternalImplementation
{
	[Token(Token = "0x400048C")]
	private static OnSessionInviteRejectedCallbackInternal s_Delegate;

	[Token(Token = "0x17000130")]
	public static OnSessionInviteRejectedCallbackInternal Delegate
	{
		[Token(Token = "0x60007B7")]
		[Address(RVA = "0x1B59D08", Offset = "0x1B55D08", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDC788]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnSessionInviteRejectedCallbackInternal result = (OnSessionInviteRejectedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDC798]
				object obj5 = 0;
				object obj6 = default;
				OnSessionInviteRejectedCallbackInternal onSessionInviteRejectedCallbackInternal = new OnSessionInviteRejectedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDC790]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onSessionInviteRejectedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnSessionInviteRejectedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnSessionInviteRejectedCallbackInternal))]
	[Token(Token = "0x60007B8")]
	[Address(RVA = "0x1B59C58", Offset = "0x1B55C58", Length = "0xB0")]
	public static void EntryPoint(ref SessionInviteRejectedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDC780]
		object obj = 0;
		if (Helper.TryGetCallback<SessionInviteRejectedCallbackInfoInternal, System.__Canon, SessionInviteRejectedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
