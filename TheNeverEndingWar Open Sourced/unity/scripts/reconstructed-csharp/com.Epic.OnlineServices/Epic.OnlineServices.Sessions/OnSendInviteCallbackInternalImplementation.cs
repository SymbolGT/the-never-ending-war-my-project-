using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000150")]
internal static class OnSendInviteCallbackInternalImplementation
{
	[Token(Token = "0x4000488")]
	private static OnSendInviteCallbackInternal s_Delegate;

	[Token(Token = "0x1700012C")]
	public static OnSendInviteCallbackInternal Delegate
	{
		[Token(Token = "0x600078F")]
		[Address(RVA = "0x1B58AF4", Offset = "0x1B54AF4", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDC6C8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnSendInviteCallbackInternal result = (OnSendInviteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDC6D8]
				object obj5 = 0;
				object obj6 = default;
				OnSendInviteCallbackInternal onSendInviteCallbackInternal = new OnSendInviteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDC6D0]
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
	[Token(Token = "0x6000790")]
	[Address(RVA = "0x1B58A48", Offset = "0x1B54A48", Length = "0xAC")]
	public static void EntryPoint(ref SendInviteCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDC6C0]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<SendInviteCallbackInfoInternal, System.__Canon, SendInviteCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v54 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
