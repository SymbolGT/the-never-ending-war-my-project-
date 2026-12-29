using System;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x2000586")]
internal static class OnFriendsUpdateCallbackInternalImplementation
{
	[Token(Token = "0x4000EF8")]
	private static OnFriendsUpdateCallbackInternal s_Delegate;

	[Token(Token = "0x17000577")]
	public static OnFriendsUpdateCallbackInternal Delegate
	{
		[Token(Token = "0x6001776")]
		[Address(RVA = "0x1B9D7B0", Offset = "0x1B997B0", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDF028]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnFriendsUpdateCallbackInternal result = (OnFriendsUpdateCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDF038]
				object obj5 = 0;
				object obj6 = default;
				OnFriendsUpdateCallbackInternal onFriendsUpdateCallbackInternal = new OnFriendsUpdateCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDF030]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onFriendsUpdateCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnFriendsUpdateCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnFriendsUpdateCallbackInternal))]
	[Token(Token = "0x6001777")]
	[Address(RVA = "0x1B9F5D8", Offset = "0x1B9B5D8", Length = "0xB0")]
	public static void EntryPoint(ref OnFriendsUpdateInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDF140]
		object obj = 0;
		if (Helper.TryGetCallback<OnFriendsUpdateInfoInternal, System.__Canon, OnFriendsUpdateInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
