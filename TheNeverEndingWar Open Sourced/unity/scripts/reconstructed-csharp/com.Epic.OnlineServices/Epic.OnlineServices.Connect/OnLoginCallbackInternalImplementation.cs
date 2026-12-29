using System;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006C4")]
internal static class OnLoginCallbackInternalImplementation
{
	[Token(Token = "0x400123C")]
	private static OnLoginCallbackInternal s_Delegate;

	[Token(Token = "0x170006DC")]
	public static OnLoginCallbackInternal Delegate
	{
		[Token(Token = "0x6001C5C")]
		[Address(RVA = "0x1BB4104", Offset = "0x1BB0104", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDFDC8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnLoginCallbackInternal result = (OnLoginCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDFDD8]
				object obj5 = 0;
				object obj6 = default;
				OnLoginCallbackInternal onLoginCallbackInternal = new OnLoginCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDFDD0]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onLoginCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnLoginCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnLoginCallbackInternal))]
	[Token(Token = "0x6001C5D")]
	[Address(RVA = "0x1BB4054", Offset = "0x1BB0054", Length = "0xB0")]
	public static void EntryPoint(ref LoginCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDFDC0]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<LoginCallbackInfoInternal, System.__Canon, LoginCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
