using System;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005E8")]
internal static class OnQueryEntitlementTokenCallbackInternalImplementation
{
	[Token(Token = "0x4001067")]
	private static OnQueryEntitlementTokenCallbackInternal s_Delegate;

	[Token(Token = "0x17000602")]
	public static OnQueryEntitlementTokenCallbackInternal Delegate
	{
		[Token(Token = "0x6001920")]
		[Address(RVA = "0x1BA3F40", Offset = "0x1B9FF40", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDF3A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryEntitlementTokenCallbackInternal result = (OnQueryEntitlementTokenCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDF3B0]
				object obj5 = 0;
				object obj6 = default;
				OnQueryEntitlementTokenCallbackInternal onQueryEntitlementTokenCallbackInternal = new OnQueryEntitlementTokenCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDF3A8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryEntitlementTokenCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryEntitlementTokenCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryEntitlementTokenCallbackInternal))]
	[Token(Token = "0x6001921")]
	[Address(RVA = "0x1BA5FAC", Offset = "0x1BA1FAC", Length = "0xB0")]
	public static void EntryPoint(ref QueryEntitlementTokenCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDBA00]
		object obj = 0;
		// not recovered: Method not found @3AE3C10
	}
}
