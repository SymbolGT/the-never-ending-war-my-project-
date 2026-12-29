using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001AE")]
internal static class SessionSearchOnFindCallbackInternalImplementation
{
	[Token(Token = "0x4000548")]
	private static SessionSearchOnFindCallbackInternal s_Delegate;

	[Token(Token = "0x17000183")]
	public static SessionSearchOnFindCallbackInternal Delegate
	{
		[Token(Token = "0x60008D8")]
		[Address(RVA = "0x1B5D288", Offset = "0x1B59288", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDC9A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			SessionSearchOnFindCallbackInternal result = (SessionSearchOnFindCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDC9B0]
				object obj5 = 0;
				object obj6 = default;
				SessionSearchOnFindCallbackInternal sessionSearchOnFindCallbackInternal = new SessionSearchOnFindCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDC9A8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = sessionSearchOnFindCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (SessionSearchOnFindCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(SessionSearchOnFindCallbackInternal))]
	[Token(Token = "0x60008D9")]
	[Address(RVA = "0x1B5DDD0", Offset = "0x1B59DD0", Length = "0xAC")]
	public static void EntryPoint(ref SessionSearchFindCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDC9D8]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<SessionSearchFindCallbackInfoInternal, System.__Canon, SessionSearchFindCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v54 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
