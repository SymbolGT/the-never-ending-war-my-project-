using System;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007EF")]
internal static class OnLoginStatusChangedCallbackInternalImplementation
{
	[Token(Token = "0x4001613")]
	private static OnLoginStatusChangedCallbackInternal s_Delegate;

	[Token(Token = "0x17000829")]
	public static OnLoginStatusChangedCallbackInternal Delegate
	{
		[Token(Token = "0x60020FC")]
		[Address(RVA = "0x1BC653C", Offset = "0x1BC253C", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE0760]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnLoginStatusChangedCallbackInternal result = (OnLoginStatusChangedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE0770]
				object obj5 = 0;
				object obj6 = default;
				OnLoginStatusChangedCallbackInternal onLoginStatusChangedCallbackInternal = new OnLoginStatusChangedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE0768]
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
	[Token(Token = "0x60020FD")]
	[Address(RVA = "0x1BC6488", Offset = "0x1BC2488", Length = "0xB4")]
	public static void EntryPoint(ref LoginStatusChangedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CE0758]
		object obj = 0;
		if (Helper.TryGetCallback<LoginStatusChangedCallbackInfoInternal, System.__Canon, LoginStatusChangedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
