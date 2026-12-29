using System;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007F5")]
internal static class OnQueryIdTokenCallbackInternalImplementation
{
	[Token(Token = "0x4001615")]
	private static OnQueryIdTokenCallbackInternal s_Delegate;

	[Token(Token = "0x1700082B")]
	public static OnQueryIdTokenCallbackInternal Delegate
	{
		[Token(Token = "0x6002110")]
		[Address(RVA = "0x1BC6E48", Offset = "0x1BC2E48", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE07C0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryIdTokenCallbackInternal result = (OnQueryIdTokenCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE07D0]
				object obj5 = 0;
				object obj6 = default;
				OnQueryIdTokenCallbackInternal onQueryIdTokenCallbackInternal = new OnQueryIdTokenCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE07C8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryIdTokenCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryIdTokenCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryIdTokenCallbackInternal))]
	[Token(Token = "0x6002111")]
	[Address(RVA = "0x1BC6D98", Offset = "0x1BC2D98", Length = "0xB0")]
	public static void EntryPoint(ref QueryIdTokenCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CE07B8]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<QueryIdTokenCallbackInfoInternal, System.__Canon, QueryIdTokenCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
