using System;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x200058B")]
internal static class OnQueryFriendsCallbackInternalImplementation
{
	[Token(Token = "0x4000F03")]
	private static OnQueryFriendsCallbackInternal s_Delegate;

	[Token(Token = "0x1700057E")]
	public static OnQueryFriendsCallbackInternal Delegate
	{
		[Token(Token = "0x600178E")]
		[Address(RVA = "0x1B9E050", Offset = "0x1B9A050", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDF048]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryFriendsCallbackInternal result = (OnQueryFriendsCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDF058]
				object obj5 = 0;
				object obj6 = default;
				OnQueryFriendsCallbackInternal onQueryFriendsCallbackInternal = new OnQueryFriendsCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDF050]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryFriendsCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryFriendsCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryFriendsCallbackInternal))]
	[Token(Token = "0x600178F")]
	[Address(RVA = "0x1B9FB0C", Offset = "0x1B9BB0C", Length = "0xB4")]
	public static void EntryPoint(ref QueryFriendsCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDF168]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<QueryFriendsCallbackInfoInternal, System.__Canon, QueryFriendsCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
