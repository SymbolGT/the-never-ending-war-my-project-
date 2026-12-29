using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000159")]
internal static class OnSessionInviteReceivedCallbackInternalImplementation
{
	[Token(Token = "0x400048B")]
	private static OnSessionInviteReceivedCallbackInternal s_Delegate;

	[Token(Token = "0x1700012F")]
	public static OnSessionInviteReceivedCallbackInternal Delegate
	{
		[Token(Token = "0x60007AD")]
		[Address(RVA = "0x1B59884", Offset = "0x1B55884", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDC758]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnSessionInviteReceivedCallbackInternal result = (OnSessionInviteReceivedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDC768]
				object obj5 = 0;
				object obj6 = default;
				OnSessionInviteReceivedCallbackInternal onSessionInviteReceivedCallbackInternal = new OnSessionInviteReceivedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDC760]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onSessionInviteReceivedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnSessionInviteReceivedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnSessionInviteReceivedCallbackInternal))]
	[Token(Token = "0x60007AE")]
	[Address(RVA = "0x1B597D4", Offset = "0x1B557D4", Length = "0xB0")]
	public static void EntryPoint(ref SessionInviteReceivedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDC750]
		object obj = 0;
		if (Helper.TryGetCallback<SessionInviteReceivedCallbackInfoInternal, System.__Canon, SessionInviteReceivedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
