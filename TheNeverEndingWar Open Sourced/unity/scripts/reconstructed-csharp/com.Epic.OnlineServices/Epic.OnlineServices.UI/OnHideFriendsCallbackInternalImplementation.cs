using System;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000079")]
internal static class OnHideFriendsCallbackInternalImplementation
{
	[Token(Token = "0x40002AA")]
	private static OnHideFriendsCallbackInternal s_Delegate;

	[Token(Token = "0x1700005E")]
	public static OnHideFriendsCallbackInternal Delegate
	{
		[Token(Token = "0x6000475")]
		[Address(RVA = "0x1B4B6D4", Offset = "0x1B476D4", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDBEC0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnHideFriendsCallbackInternal result = (OnHideFriendsCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDBED0]
				object obj5 = 0;
				object obj6 = default;
				OnHideFriendsCallbackInternal onHideFriendsCallbackInternal = new OnHideFriendsCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDBEC8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onHideFriendsCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnHideFriendsCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnHideFriendsCallbackInternal))]
	[Token(Token = "0x6000476")]
	[Address(RVA = "0x1B4B620", Offset = "0x1B47620", Length = "0xB4")]
	public static void EntryPoint(ref HideFriendsCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDBEB8]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<HideFriendsCallbackInfoInternal, System.__Canon, HideFriendsCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
