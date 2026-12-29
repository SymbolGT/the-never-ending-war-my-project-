using System;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x200008B")]
internal static class OnShowFriendsCallbackInternalImplementation
{
	[Token(Token = "0x40002C8")]
	private static OnShowFriendsCallbackInternal s_Delegate;

	[Token(Token = "0x1700006A")]
	public static OnShowFriendsCallbackInternal Delegate
	{
		[Token(Token = "0x60004B1")]
		[Address(RVA = "0x1B4CB04", Offset = "0x1B48B04", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDBF90]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnShowFriendsCallbackInternal result = (OnShowFriendsCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDBFA0]
				object obj5 = 0;
				object obj6 = default;
				OnShowFriendsCallbackInternal onShowFriendsCallbackInternal = new OnShowFriendsCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDBF98]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onShowFriendsCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnShowFriendsCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnShowFriendsCallbackInternal))]
	[Token(Token = "0x60004B2")]
	[Address(RVA = "0x1B4CA50", Offset = "0x1B48A50", Length = "0xB4")]
	public static void EntryPoint(ref ShowFriendsCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDBF88]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<ShowFriendsCallbackInfoInternal, System.__Canon, ShowFriendsCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
