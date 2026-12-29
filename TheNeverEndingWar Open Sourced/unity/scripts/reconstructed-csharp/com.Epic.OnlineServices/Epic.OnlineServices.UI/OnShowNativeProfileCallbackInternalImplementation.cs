using System;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x200008E")]
internal static class OnShowNativeProfileCallbackInternalImplementation
{
	[Token(Token = "0x40002C9")]
	private static OnShowNativeProfileCallbackInternal s_Delegate;

	[Token(Token = "0x1700006B")]
	public static OnShowNativeProfileCallbackInternal Delegate
	{
		[Token(Token = "0x60004BB")]
		[Address(RVA = "0x1B4CF88", Offset = "0x1B48F88", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDBFC0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnShowNativeProfileCallbackInternal result = (OnShowNativeProfileCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDBFD0]
				object obj5 = 0;
				object obj6 = default;
				OnShowNativeProfileCallbackInternal onShowNativeProfileCallbackInternal = new OnShowNativeProfileCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDBFC8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onShowNativeProfileCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnShowNativeProfileCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnShowNativeProfileCallbackInternal))]
	[Token(Token = "0x60004BC")]
	[Address(RVA = "0x1B4CED8", Offset = "0x1B48ED8", Length = "0xB0")]
	public static void EntryPoint(ref ShowNativeProfileCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDBFB8]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<ShowNativeProfileCallbackInfoInternal, System.__Canon, ShowNativeProfileCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
