using System;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x200058E")]
internal static class OnRejectInviteCallbackInternalImplementation
{
	[Token(Token = "0x4000F04")]
	private static OnRejectInviteCallbackInternal s_Delegate;

	[Token(Token = "0x1700057F")]
	public static OnRejectInviteCallbackInternal Delegate
	{
		[Token(Token = "0x6001798")]
		[Address(RVA = "0x1B9E314", Offset = "0x1B9A314", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDF068]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnRejectInviteCallbackInternal result = (OnRejectInviteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDF078]
				object obj5 = 0;
				object obj6 = default;
				OnRejectInviteCallbackInternal onRejectInviteCallbackInternal = new OnRejectInviteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDF070]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onRejectInviteCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnRejectInviteCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnRejectInviteCallbackInternal))]
	[Token(Token = "0x6001799")]
	[Address(RVA = "0x1B9FEE0", Offset = "0x1B9BEE0", Length = "0xB0")]
	public static void EntryPoint(ref RejectInviteCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDF180]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<RejectInviteCallbackInfoInternal, System.__Canon, RejectInviteCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
