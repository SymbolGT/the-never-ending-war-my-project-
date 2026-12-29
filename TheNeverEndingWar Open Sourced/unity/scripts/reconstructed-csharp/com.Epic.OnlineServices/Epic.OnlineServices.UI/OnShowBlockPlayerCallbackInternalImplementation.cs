using System;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000086")]
internal static class OnShowBlockPlayerCallbackInternalImplementation
{
	[Token(Token = "0x40002BF")]
	private static OnShowBlockPlayerCallbackInternal s_Delegate;

	[Token(Token = "0x17000064")]
	public static OnShowBlockPlayerCallbackInternal Delegate
	{
		[Token(Token = "0x600049B")]
		[Address(RVA = "0x1B4C51C", Offset = "0x1B4851C", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDBF50]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnShowBlockPlayerCallbackInternal result = (OnShowBlockPlayerCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDBF60]
				object obj5 = 0;
				object obj6 = default;
				OnShowBlockPlayerCallbackInternal onShowBlockPlayerCallbackInternal = new OnShowBlockPlayerCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDBF58]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onShowBlockPlayerCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnShowBlockPlayerCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnShowBlockPlayerCallbackInternal))]
	[Token(Token = "0x600049C")]
	[Address(RVA = "0x1B4C46C", Offset = "0x1B4846C", Length = "0xB0")]
	public static void EntryPoint(ref OnShowBlockPlayerCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDBF48]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<OnShowBlockPlayerCallbackInfoInternal, System.__Canon, OnShowBlockPlayerCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
