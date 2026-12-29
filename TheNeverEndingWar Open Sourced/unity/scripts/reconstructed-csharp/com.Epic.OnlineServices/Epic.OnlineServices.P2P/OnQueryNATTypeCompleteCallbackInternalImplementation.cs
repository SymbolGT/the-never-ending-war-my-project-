using System;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200088D")]
internal static class OnQueryNATTypeCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40017EA")]
	private static OnQueryNATTypeCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x170008E8")]
	public static OnQueryNATTypeCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6002381")]
		[Address(RVA = "0x1BCE9FC", Offset = "0x1BCA9FC", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE0C40]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryNATTypeCompleteCallbackInternal result = (OnQueryNATTypeCompleteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE0C50]
				object obj5 = 0;
				object obj6 = default;
				OnQueryNATTypeCompleteCallbackInternal onQueryNATTypeCompleteCallbackInternal = new OnQueryNATTypeCompleteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE0C48]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryNATTypeCompleteCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryNATTypeCompleteCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryNATTypeCompleteCallbackInternal))]
	[Token(Token = "0x6002382")]
	[Address(RVA = "0x1BD1950", Offset = "0x1BCD950", Length = "0xB4")]
	public static void EntryPoint(ref OnQueryNATTypeCompleteInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CE0DA8]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<OnQueryNATTypeCompleteInfoInternal, System.__Canon, OnQueryNATTypeCompleteInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
