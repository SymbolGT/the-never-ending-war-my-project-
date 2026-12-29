using System;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005E5")]
internal static class OnCheckoutCallbackInternalImplementation
{
	[Token(Token = "0x4001066")]
	private static OnCheckoutCallbackInternal s_Delegate;

	[Token(Token = "0x17000601")]
	public static OnCheckoutCallbackInternal Delegate
	{
		[Token(Token = "0x6001916")]
		[Address(RVA = "0x1BA2484", Offset = "0x1B9E484", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDF350]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnCheckoutCallbackInternal result = (OnCheckoutCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDF360]
				object obj5 = 0;
				object obj6 = default;
				OnCheckoutCallbackInternal onCheckoutCallbackInternal = new OnCheckoutCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDF358]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onCheckoutCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnCheckoutCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnCheckoutCallbackInternal))]
	[Token(Token = "0x6001917")]
	[Address(RVA = "0x1BA5BD8", Offset = "0x1BA1BD8", Length = "0xB4")]
	public static void EntryPoint(ref CheckoutCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDF558]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<CheckoutCallbackInfoInternal, System.__Canon, CheckoutCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v57 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
