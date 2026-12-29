using System;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x200052C")]
internal static class OnQueryAgeGateCallbackInternalImplementation
{
	[Token(Token = "0x4000E2A")]
	private static OnQueryAgeGateCallbackInternal s_Delegate;

	[Token(Token = "0x17000520")]
	public static OnQueryAgeGateCallbackInternal Delegate
	{
		[Token(Token = "0x6001631")]
		[Address(RVA = "0x1B98CB4", Offset = "0x1B94CB4", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDED30]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryAgeGateCallbackInternal result = (OnQueryAgeGateCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDED40]
				object obj5 = 0;
				object obj6 = default;
				OnQueryAgeGateCallbackInternal onQueryAgeGateCallbackInternal = new OnQueryAgeGateCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDED38]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryAgeGateCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryAgeGateCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryAgeGateCallbackInternal))]
	[Token(Token = "0x6001632")]
	[Address(RVA = "0x1B99D38", Offset = "0x1B95D38", Length = "0xB0")]
	public static void EntryPoint(ref QueryAgeGateCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDEDA0]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<QueryAgeGateCallbackInfoInternal, System.__Canon, QueryAgeGateCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
