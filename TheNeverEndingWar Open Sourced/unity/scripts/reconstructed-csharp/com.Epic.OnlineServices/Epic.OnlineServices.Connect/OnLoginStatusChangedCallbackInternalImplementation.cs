using System;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006C7")]
internal static class OnLoginStatusChangedCallbackInternalImplementation
{
	[Token(Token = "0x400123D")]
	private static OnLoginStatusChangedCallbackInternal s_Delegate;

	[Token(Token = "0x170006DD")]
	public static OnLoginStatusChangedCallbackInternal Delegate
	{
		[Token(Token = "0x6001C66")]
		[Address(RVA = "0x1BB458C", Offset = "0x1BB058C", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDFDF8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnLoginStatusChangedCallbackInternal result = (OnLoginStatusChangedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDFE08]
				object obj5 = 0;
				object obj6 = default;
				OnLoginStatusChangedCallbackInternal onLoginStatusChangedCallbackInternal = new OnLoginStatusChangedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDFE00]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onLoginStatusChangedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnLoginStatusChangedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnLoginStatusChangedCallbackInternal))]
	[Token(Token = "0x6001C67")]
	[Address(RVA = "0x1BB44D8", Offset = "0x1BB04D8", Length = "0xB4")]
	public static void EntryPoint(ref LoginStatusChangedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDFDF0]
		object obj = 0;
		if (Helper.TryGetCallback<LoginStatusChangedCallbackInfoInternal, System.__Canon, LoginStatusChangedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
