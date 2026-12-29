using System;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x200055A")]
internal static class OnUserLoginStatusChangedCallbackInternalImplementation
{
	[Token(Token = "0x4000E91")]
	private static OnUserLoginStatusChangedCallbackInternal s_Delegate;

	[Token(Token = "0x1700054B")]
	public static OnUserLoginStatusChangedCallbackInternal Delegate
	{
		[Token(Token = "0x60016D1")]
		[Address(RVA = "0x1B9B9B0", Offset = "0x1B979B0", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDEEE8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnUserLoginStatusChangedCallbackInternal result = (OnUserLoginStatusChangedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDEEF8]
				object obj5 = 0;
				object obj6 = default;
				OnUserLoginStatusChangedCallbackInternal onUserLoginStatusChangedCallbackInternal = new OnUserLoginStatusChangedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDEEF0]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onUserLoginStatusChangedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnUserLoginStatusChangedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnUserLoginStatusChangedCallbackInternal))]
	[Token(Token = "0x60016D2")]
	[Address(RVA = "0x1B9C520", Offset = "0x1B98520", Length = "0xB4")]
	public static void EntryPoint(ref UserLoginStatusChangedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDEF50]
		object obj = 0;
		if (Helper.TryGetCallback<UserLoginStatusChangedCallbackInfoInternal, System.__Canon, UserLoginStatusChangedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
