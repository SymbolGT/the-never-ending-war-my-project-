using System;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000660")]
internal static class OnSendCustomInviteCallbackInternalImplementation
{
	[Token(Token = "0x400114B")]
	private static OnSendCustomInviteCallbackInternal s_Delegate;

	[Token(Token = "0x1700066F")]
	public static OnSendCustomInviteCallbackInternal Delegate
	{
		[Token(Token = "0x6001ADC")]
		[Address(RVA = "0x1BAAB80", Offset = "0x1BA6B80", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDF880]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnSendCustomInviteCallbackInternal result = (OnSendCustomInviteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDF890]
				object obj5 = 0;
				object obj6 = default;
				OnSendCustomInviteCallbackInternal onSendCustomInviteCallbackInternal = new OnSendCustomInviteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDF888]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onSendCustomInviteCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnSendCustomInviteCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnSendCustomInviteCallbackInternal))]
	[Token(Token = "0x6001ADD")]
	[Address(RVA = "0x1BADBF4", Offset = "0x1BA9BF4", Length = "0xB0")]
	public static void EntryPoint(ref SendCustomInviteCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDF9F0]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<SendCustomInviteCallbackInfoInternal, System.__Canon, SendCustomInviteCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
