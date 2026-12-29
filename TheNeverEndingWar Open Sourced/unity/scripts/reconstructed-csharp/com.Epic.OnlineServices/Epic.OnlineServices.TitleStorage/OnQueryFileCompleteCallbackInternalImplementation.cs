using System;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000C5")]
internal static class OnQueryFileCompleteCallbackInternalImplementation
{
	[Token(Token = "0x4000368")]
	private static OnQueryFileCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x170000AD")]
	public static OnQueryFileCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x60005A5")]
		[Address(RVA = "0x1B50A88", Offset = "0x1B4CA88", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDC1A8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryFileCompleteCallbackInternal result = (OnQueryFileCompleteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDC1B8]
				object obj5 = 0;
				object obj6 = default;
				OnQueryFileCompleteCallbackInternal onQueryFileCompleteCallbackInternal = new OnQueryFileCompleteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDC1B0]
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
	[Token(Token = "0x60005A6")]
	[Address(RVA = "0x1B509D4", Offset = "0x1B4C9D4", Length = "0xB4")]
	public static void EntryPoint(ref QueryFileCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDC1A0]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<QueryFileCallbackInfoInternal, System.__Canon, QueryFileCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
