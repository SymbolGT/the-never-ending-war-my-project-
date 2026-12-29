using System;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200037A")]
internal static class OnQueryFileListCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40009E8")]
	private static OnQueryFileListCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x1700036E")]
	public static OnQueryFileListCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6000FD9")]
		[Address(RVA = "0x1B7D1BC", Offset = "0x1B791BC", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDDCD8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryFileListCompleteCallbackInternal result = (OnQueryFileListCompleteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDDCE8]
				object obj5 = 0;
				object obj6 = default;
				OnQueryFileListCompleteCallbackInternal onQueryFileListCompleteCallbackInternal = new OnQueryFileListCompleteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDDCE0]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryFileListCompleteCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryFileListCompleteCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryFileListCompleteCallbackInternal))]
	[Token(Token = "0x6000FDA")]
	[Address(RVA = "0x1B7D10C", Offset = "0x1B7910C", Length = "0xB0")]
	public static void EntryPoint(ref QueryFileListCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDDCD0]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<QueryFileListCallbackInfoInternal, System.__Canon, QueryFileListCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
