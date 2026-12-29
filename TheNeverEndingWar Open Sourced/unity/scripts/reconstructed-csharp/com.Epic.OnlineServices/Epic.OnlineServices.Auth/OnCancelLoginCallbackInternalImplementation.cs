using System;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007E3")]
internal static class OnCancelLoginCallbackInternalImplementation
{
	[Token(Token = "0x400160F")]
	private static OnCancelLoginCallbackInternal s_Delegate;

	[Token(Token = "0x17000825")]
	public static OnCancelLoginCallbackInternal Delegate
	{
		[Token(Token = "0x60020D4")]
		[Address(RVA = "0x1BC2DF0", Offset = "0x1BBEDF0", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE0568]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnCancelLoginCallbackInternal result = (OnCancelLoginCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE0578]
				object obj5 = 0;
				object obj6 = default;
				OnCancelLoginCallbackInternal onCancelLoginCallbackInternal = new OnCancelLoginCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE0570]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onCancelLoginCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnCancelLoginCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnCancelLoginCallbackInternal))]
	[Token(Token = "0x60020D5")]
	[Address(RVA = "0x1BC53D8", Offset = "0x1BC13D8", Length = "0xAC")]
	public static void EntryPoint(ref CancelLoginCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CE06C8]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<CancelLoginCallbackInfoInternal, System.__Canon, CancelLoginCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v54 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
