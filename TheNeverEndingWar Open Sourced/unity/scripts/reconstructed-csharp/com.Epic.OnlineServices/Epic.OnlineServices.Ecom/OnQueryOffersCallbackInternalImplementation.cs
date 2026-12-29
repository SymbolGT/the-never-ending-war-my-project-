using System;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005EE")]
internal static class OnQueryOffersCallbackInternalImplementation
{
	[Token(Token = "0x4001069")]
	private static OnQueryOffersCallbackInternal s_Delegate;

	[Token(Token = "0x17000604")]
	public static OnQueryOffersCallbackInternal Delegate
	{
		[Token(Token = "0x6001934")]
		[Address(RVA = "0x1BA44F0", Offset = "0x1BA04F0", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDF3E0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryOffersCallbackInternal result = (OnQueryOffersCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDF3F0]
				object obj5 = 0;
				object obj6 = default;
				OnQueryOffersCallbackInternal onQueryOffersCallbackInternal = new OnQueryOffersCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDF3E8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryOffersCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryOffersCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryOffersCallbackInternal))]
	[Token(Token = "0x6001935")]
	[Address(RVA = "0x1BA6750", Offset = "0x1BA2750", Length = "0xB4")]
	public static void EntryPoint(ref QueryOffersCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDF5A0]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<QueryOffersCallbackInfoInternal, System.__Canon, QueryOffersCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
