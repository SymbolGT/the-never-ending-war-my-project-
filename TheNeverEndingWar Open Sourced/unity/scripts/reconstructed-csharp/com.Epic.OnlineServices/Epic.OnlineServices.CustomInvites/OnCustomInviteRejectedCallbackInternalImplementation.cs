using System;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x200064A")]
internal static class OnCustomInviteRejectedCallbackInternalImplementation
{
	[Token(Token = "0x4001139")]
	private static OnCustomInviteRejectedCallbackInternal s_Delegate;

	[Token(Token = "0x17000661")]
	public static OnCustomInviteRejectedCallbackInternal Delegate
	{
		[Token(Token = "0x6001A8C")]
		[Address(RVA = "0x1BA9534", Offset = "0x1BA5534", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDF7A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnCustomInviteRejectedCallbackInternal result = (OnCustomInviteRejectedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDF7B0]
				object obj5 = 0;
				object obj6 = default;
				OnCustomInviteRejectedCallbackInternal onCustomInviteRejectedCallbackInternal = new OnCustomInviteRejectedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDF7A8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onCustomInviteRejectedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnCustomInviteRejectedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnCustomInviteRejectedCallbackInternal))]
	[Token(Token = "0x6001A8D")]
	[Address(RVA = "0x1BAC2A0", Offset = "0x1BA82A0", Length = "0xB0")]
	public static void EntryPoint(ref CustomInviteRejectedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDF940]
		object obj = 0;
		if (Helper.TryGetCallback<CustomInviteRejectedCallbackInfoInternal, System.__Canon, CustomInviteRejectedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
