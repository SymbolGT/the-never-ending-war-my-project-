using System;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000591")]
internal static class OnSendInviteCallbackInternalImplementation
{
	[Token(Token = "0x4000F05")]
	private static OnSendInviteCallbackInternal s_Delegate;

	[Token(Token = "0x17000580")]
	public static OnSendInviteCallbackInternal Delegate
	{
		[Token(Token = "0x60017A2")]
		[Address(RVA = "0x1B9E6C0", Offset = "0x1B9A6C0", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDF088]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnSendInviteCallbackInternal result = (OnSendInviteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDF098]
				object obj5 = 0;
				object obj6 = default;
				OnSendInviteCallbackInternal onSendInviteCallbackInternal = new OnSendInviteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDF090]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onSendInviteCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnSendInviteCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnSendInviteCallbackInternal))]
	[Token(Token = "0x60017A3")]
	[Address(RVA = "0x1BA02B0", Offset = "0x1B9C2B0", Length = "0xB0")]
	public static void EntryPoint(ref SendInviteCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDF198]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<SendInviteCallbackInfoInternal, System.__Canon, SendInviteCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
