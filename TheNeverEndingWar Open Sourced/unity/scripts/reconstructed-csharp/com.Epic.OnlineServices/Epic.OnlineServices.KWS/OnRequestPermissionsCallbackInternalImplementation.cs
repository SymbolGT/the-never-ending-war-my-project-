using System;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000532")]
internal static class OnRequestPermissionsCallbackInternalImplementation
{
	[Token(Token = "0x4000E2C")]
	private static OnRequestPermissionsCallbackInternal s_Delegate;

	[Token(Token = "0x17000522")]
	public static OnRequestPermissionsCallbackInternal Delegate
	{
		[Token(Token = "0x6001645")]
		[Address(RVA = "0x1B9A648", Offset = "0x1B96648", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDEDF0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnRequestPermissionsCallbackInternal result = (OnRequestPermissionsCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDEE00]
				object obj5 = 0;
				object obj6 = default;
				OnRequestPermissionsCallbackInternal onRequestPermissionsCallbackInternal = new OnRequestPermissionsCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDEDF8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onRequestPermissionsCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnRequestPermissionsCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnRequestPermissionsCallbackInternal))]
	[Token(Token = "0x6001646")]
	[Address(RVA = "0x1B9A594", Offset = "0x1B96594", Length = "0xB4")]
	public static void EntryPoint(ref RequestPermissionsCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDEDE8]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<RequestPermissionsCallbackInfoInternal, System.__Canon, RequestPermissionsCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
