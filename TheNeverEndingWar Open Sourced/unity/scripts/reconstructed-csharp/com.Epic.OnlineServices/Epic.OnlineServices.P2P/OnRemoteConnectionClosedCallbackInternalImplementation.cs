using System;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000892")]
internal static class OnRemoteConnectionClosedCallbackInternalImplementation
{
	[Token(Token = "0x40017F1")]
	private static OnRemoteConnectionClosedCallbackInternal s_Delegate;

	[Token(Token = "0x170008ED")]
	public static OnRemoteConnectionClosedCallbackInternal Delegate
	{
		[Token(Token = "0x6002395")]
		[Address(RVA = "0x1BCD700", Offset = "0x1BC9700", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE0BA8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnRemoteConnectionClosedCallbackInternal result = (OnRemoteConnectionClosedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE0BB8]
				object obj5 = 0;
				object obj6 = default;
				OnRemoteConnectionClosedCallbackInternal onRemoteConnectionClosedCallbackInternal = new OnRemoteConnectionClosedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE0BB0]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onRemoteConnectionClosedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnRemoteConnectionClosedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnRemoteConnectionClosedCallbackInternal))]
	[Token(Token = "0x6002396")]
	[Address(RVA = "0x1BD1E20", Offset = "0x1BCDE20", Length = "0xB4")]
	public static void EntryPoint(ref OnRemoteConnectionClosedInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CE0DC0]
		object obj = 0;
		if (Helper.TryGetCallback<OnRemoteConnectionClosedInfoInternal, System.__Canon, OnRemoteConnectionClosedInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v58 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
