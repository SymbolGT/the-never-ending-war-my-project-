using System;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000C8")]
internal static class OnQueryFileListCompleteCallbackInternalImplementation
{
	[Token(Token = "0x4000369")]
	private static OnQueryFileListCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x170000AE")]
	public static OnQueryFileListCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x60005AF")]
		[Address(RVA = "0x1B50F0C", Offset = "0x1B4CF0C", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDC1D8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryFileListCompleteCallbackInternal result = (OnQueryFileListCompleteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDC1E8]
				object obj5 = 0;
				object obj6 = default;
				OnQueryFileListCompleteCallbackInternal onQueryFileListCompleteCallbackInternal = new OnQueryFileListCompleteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDC1E0]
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
	[Token(Token = "0x60005B0")]
	[Address(RVA = "0x1B50E5C", Offset = "0x1B4CE5C", Length = "0xB0")]
	public static void EntryPoint(ref QueryFileListCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDC1D0]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<QueryFileListCallbackInfoInternal, System.__Canon, QueryFileListCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
