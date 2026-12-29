using System;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000042")]
internal static class OnQueryUserInfoByExternalAccountCallbackInternalImplementation
{
	[Token(Token = "0x40001AB")]
	private static OnQueryUserInfoByExternalAccountCallbackInternal s_Delegate;

	[Token(Token = "0x1700002A")]
	public static OnQueryUserInfoByExternalAccountCallbackInternal Delegate
	{
		[Token(Token = "0x60003BF")]
		[Address(RVA = "0x1B48E1C", Offset = "0x1B44E1C", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDBD30]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryUserInfoByExternalAccountCallbackInternal result = (OnQueryUserInfoByExternalAccountCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDBD40]
				object obj5 = 0;
				object obj6 = default;
				OnQueryUserInfoByExternalAccountCallbackInternal onQueryUserInfoByExternalAccountCallbackInternal = new OnQueryUserInfoByExternalAccountCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDBD38]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryUserInfoByExternalAccountCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryUserInfoByExternalAccountCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryUserInfoByExternalAccountCallbackInternal))]
	[Token(Token = "0x60003C0")]
	[Address(RVA = "0x1B48D68", Offset = "0x1B44D68", Length = "0xB4")]
	public static void EntryPoint(ref QueryUserInfoByExternalAccountCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDBD28]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<QueryUserInfoByExternalAccountCallbackInfoInternal, System.__Canon, QueryUserInfoByExternalAccountCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
