using System;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x200052F")]
internal static class OnQueryPermissionsCallbackInternalImplementation
{
	[Token(Token = "0x4000E2B")]
	private static OnQueryPermissionsCallbackInternal s_Delegate;

	[Token(Token = "0x17000521")]
	public static OnQueryPermissionsCallbackInternal Delegate
	{
		[Token(Token = "0x600163B")]
		[Address(RVA = "0x1B9A1BC", Offset = "0x1B961BC", Length = "0xB8")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDEDC0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryPermissionsCallbackInternal result = (OnQueryPermissionsCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDEDD0]
				object obj5 = 0;
				object obj6 = default;
				OnQueryPermissionsCallbackInternal onQueryPermissionsCallbackInternal = new OnQueryPermissionsCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDEDC8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v68 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryPermissionsCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v73 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryPermissionsCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryPermissionsCallbackInternal))]
	[Token(Token = "0x600163C")]
	[Address(RVA = "0x1B9A108", Offset = "0x1B96108", Length = "0xB4")]
	public static void EntryPoint(ref QueryPermissionsCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDEDB8]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<QueryPermissionsCallbackInfoInternal, System.__Canon, QueryPermissionsCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v57 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
