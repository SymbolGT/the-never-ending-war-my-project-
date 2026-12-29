using System;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006CA")]
internal static class OnLogoutCallbackInternalImplementation
{
	[Token(Token = "0x400123E")]
	private static OnLogoutCallbackInternal s_Delegate;

	[Token(Token = "0x170006DE")]
	public static OnLogoutCallbackInternal Delegate
	{
		[Token(Token = "0x6001C70")]
		[Address(RVA = "0x1BB4A14", Offset = "0x1BB0A14", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDFE28]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnLogoutCallbackInternal result = (OnLogoutCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDFE38]
				object obj5 = 0;
				object obj6 = default;
				OnLogoutCallbackInternal onLogoutCallbackInternal = new OnLogoutCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDFE30]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onLogoutCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnLogoutCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnLogoutCallbackInternal))]
	[Token(Token = "0x6001C71")]
	[Address(RVA = "0x1BB4960", Offset = "0x1BB0960", Length = "0xB4")]
	public static void EntryPoint(ref LogoutCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDFE20]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<LogoutCallbackInfoInternal, System.__Canon, LogoutCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
