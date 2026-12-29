using System;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007EC")]
internal static class OnLoginCallbackInternalImplementation
{
	[Token(Token = "0x4001612")]
	private static OnLoginCallbackInternal s_Delegate;

	[Token(Token = "0x17000828")]
	public static OnLoginCallbackInternal Delegate
	{
		[Token(Token = "0x60020F2")]
		[Address(RVA = "0x1BC60B4", Offset = "0x1BC20B4", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE0730]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnLoginCallbackInternal result = (OnLoginCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE0740]
				object obj5 = 0;
				object obj6 = default;
				OnLoginCallbackInternal onLoginCallbackInternal = new OnLoginCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE0738]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onLoginCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnLoginCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnLoginCallbackInternal))]
	[Token(Token = "0x60020F3")]
	[Address(RVA = "0x1BC5FFC", Offset = "0x1BC1FFC", Length = "0xB8")]
	public static void EntryPoint(ref LoginCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CE0728]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<LoginCallbackInfoInternal, System.__Canon, LoginCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v59 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
