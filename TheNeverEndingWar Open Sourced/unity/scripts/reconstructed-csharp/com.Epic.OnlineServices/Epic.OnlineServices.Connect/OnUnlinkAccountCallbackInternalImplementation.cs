using System;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006D6")]
internal static class OnUnlinkAccountCallbackInternalImplementation
{
	[Token(Token = "0x4001242")]
	private static OnUnlinkAccountCallbackInternal s_Delegate;

	[Token(Token = "0x170006E2")]
	public static OnUnlinkAccountCallbackInternal Delegate
	{
		[Token(Token = "0x6001C98")]
		[Address(RVA = "0x1BB5C34", Offset = "0x1BB1C34", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDFEE8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnUnlinkAccountCallbackInternal result = (OnUnlinkAccountCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDFEF8]
				object obj5 = 0;
				object obj6 = default;
				OnUnlinkAccountCallbackInternal onUnlinkAccountCallbackInternal = new OnUnlinkAccountCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDFEF0]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onUnlinkAccountCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnUnlinkAccountCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnUnlinkAccountCallbackInternal))]
	[Token(Token = "0x6001C99")]
	[Address(RVA = "0x1BB5B80", Offset = "0x1BB1B80", Length = "0xB4")]
	public static void EntryPoint(ref UnlinkAccountCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDFEE0]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<UnlinkAccountCallbackInfoInternal, System.__Canon, UnlinkAccountCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
