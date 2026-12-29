using System;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006B8")]
internal static class OnCreateDeviceIdCallbackInternalImplementation
{
	[Token(Token = "0x4001238")]
	private static OnCreateDeviceIdCallbackInternal s_Delegate;

	[Token(Token = "0x170006D8")]
	public static OnCreateDeviceIdCallbackInternal Delegate
	{
		[Token(Token = "0x6001C34")]
		[Address(RVA = "0x1BB2EF0", Offset = "0x1BAEEF0", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDFD08]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnCreateDeviceIdCallbackInternal result = (OnCreateDeviceIdCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDFD18]
				object obj5 = 0;
				object obj6 = default;
				OnCreateDeviceIdCallbackInternal onCreateDeviceIdCallbackInternal = new OnCreateDeviceIdCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDFD10]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onCreateDeviceIdCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnCreateDeviceIdCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnCreateDeviceIdCallbackInternal))]
	[Token(Token = "0x6001C35")]
	[Address(RVA = "0x1BB2E44", Offset = "0x1BAEE44", Length = "0xAC")]
	public static void EntryPoint(ref CreateDeviceIdCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDFD00]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<CreateDeviceIdCallbackInfoInternal, System.__Canon, CreateDeviceIdCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v54 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
