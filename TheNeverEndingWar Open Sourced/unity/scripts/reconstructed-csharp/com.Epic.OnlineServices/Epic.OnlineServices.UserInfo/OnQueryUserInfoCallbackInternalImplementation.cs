using System;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000045")]
internal static class OnQueryUserInfoCallbackInternalImplementation
{
	[Token(Token = "0x40001AC")]
	private static OnQueryUserInfoCallbackInternal s_Delegate;

	[Token(Token = "0x1700002B")]
	public static OnQueryUserInfoCallbackInternal Delegate
	{
		[Token(Token = "0x60003C9")]
		[Address(RVA = "0x1B492A0", Offset = "0x1B452A0", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDBD60]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryUserInfoCallbackInternal result = (OnQueryUserInfoCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDBD70]
				object obj5 = 0;
				object obj6 = default;
				OnQueryUserInfoCallbackInternal onQueryUserInfoCallbackInternal = new OnQueryUserInfoCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDBD68]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryUserInfoCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryUserInfoCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryUserInfoCallbackInternal))]
	[Token(Token = "0x60003CA")]
	[Address(RVA = "0x1B491F0", Offset = "0x1B451F0", Length = "0xB0")]
	public static void EntryPoint(ref QueryUserInfoCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDBD58]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<QueryUserInfoCallbackInfoInternal, System.__Canon, QueryUserInfoCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
