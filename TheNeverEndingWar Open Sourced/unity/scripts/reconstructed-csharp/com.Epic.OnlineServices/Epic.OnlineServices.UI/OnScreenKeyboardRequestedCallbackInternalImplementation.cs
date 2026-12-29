using System;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000080")]
internal static class OnScreenKeyboardRequestedCallbackInternalImplementation
{
	[Token(Token = "0x40002B0")]
	private static OnScreenKeyboardRequestedCallbackInternal s_Delegate;

	[Token(Token = "0x17000060")]
	public static OnScreenKeyboardRequestedCallbackInternal Delegate
	{
		[Token(Token = "0x6000489")]
		[Address(RVA = "0x1B4BFD4", Offset = "0x1B47FD4", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDBF20]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnScreenKeyboardRequestedCallbackInternal result = (OnScreenKeyboardRequestedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDBF30]
				object obj5 = 0;
				object obj6 = default;
				OnScreenKeyboardRequestedCallbackInternal onScreenKeyboardRequestedCallbackInternal = new OnScreenKeyboardRequestedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDBF28]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onScreenKeyboardRequestedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnScreenKeyboardRequestedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnScreenKeyboardRequestedCallbackInternal))]
	[Token(Token = "0x600048A")]
	[Address(RVA = "0x1B4BF28", Offset = "0x1B47F28", Length = "0xAC")]
	public static void EntryPoint(ref OnScreenKeyboardRequestedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDBF18]
		object obj = 0;
		if (Helper.TryGetCallback<OnScreenKeyboardRequestedCallbackInfoInternal, System.__Canon, OnScreenKeyboardRequestedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v54 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
