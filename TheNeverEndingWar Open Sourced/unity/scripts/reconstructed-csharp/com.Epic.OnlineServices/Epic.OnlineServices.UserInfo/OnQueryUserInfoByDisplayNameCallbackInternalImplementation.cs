using System;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x200003F")]
internal static class OnQueryUserInfoByDisplayNameCallbackInternalImplementation
{
	[Token(Token = "0x40001AA")]
	private static OnQueryUserInfoByDisplayNameCallbackInternal s_Delegate;

	[Token(Token = "0x17000029")]
	public static OnQueryUserInfoByDisplayNameCallbackInternal Delegate
	{
		[Token(Token = "0x60003B5")]
		[Address(RVA = "0x1B48994", Offset = "0x1B44994", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDBD00]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryUserInfoByDisplayNameCallbackInternal result = (OnQueryUserInfoByDisplayNameCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDBD10]
				object obj5 = 0;
				object obj6 = default;
				OnQueryUserInfoByDisplayNameCallbackInternal onQueryUserInfoByDisplayNameCallbackInternal = new OnQueryUserInfoByDisplayNameCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDBD08]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryUserInfoByDisplayNameCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryUserInfoByDisplayNameCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryUserInfoByDisplayNameCallbackInternal))]
	[Token(Token = "0x60003B6")]
	[Address(RVA = "0x1B488E4", Offset = "0x1B448E4", Length = "0xB0")]
	public static void EntryPoint(ref QueryUserInfoByDisplayNameCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDBCF8]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<QueryUserInfoByDisplayNameCallbackInfoInternal, System.__Canon, QueryUserInfoByDisplayNameCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
