using System;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000377")]
internal static class OnQueryFileCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40009E7")]
	private static OnQueryFileCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x1700036D")]
	public static OnQueryFileCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6000FCF")]
		[Address(RVA = "0x1B7CD38", Offset = "0x1B78D38", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDDCA8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryFileCompleteCallbackInternal result = (OnQueryFileCompleteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDDCB8]
				object obj5 = 0;
				object obj6 = default;
				OnQueryFileCompleteCallbackInternal onQueryFileCompleteCallbackInternal = new OnQueryFileCompleteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDDCB0]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryFileCompleteCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryFileCompleteCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryFileCompleteCallbackInternal))]
	[Token(Token = "0x6000FD0")]
	[Address(RVA = "0x1B7CC84", Offset = "0x1B78C84", Length = "0xB4")]
	public static void EntryPoint(ref QueryFileCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDDCA0]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<QueryFileCallbackInfoInternal, System.__Canon, QueryFileCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
