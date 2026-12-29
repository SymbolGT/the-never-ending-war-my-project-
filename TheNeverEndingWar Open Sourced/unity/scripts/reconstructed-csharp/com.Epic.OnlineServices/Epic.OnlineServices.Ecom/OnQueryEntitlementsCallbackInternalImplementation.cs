using System;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005EB")]
internal static class OnQueryEntitlementsCallbackInternalImplementation
{
	[Token(Token = "0x4001068")]
	private static OnQueryEntitlementsCallbackInternal s_Delegate;

	[Token(Token = "0x17000603")]
	public static OnQueryEntitlementsCallbackInternal Delegate
	{
		[Token(Token = "0x600192A")]
		[Address(RVA = "0x1BA422C", Offset = "0x1BA022C", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDF3C0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryEntitlementsCallbackInternal result = (OnQueryEntitlementsCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDF3D0]
				object obj5 = 0;
				object obj6 = default;
				OnQueryEntitlementsCallbackInternal onQueryEntitlementsCallbackInternal = new OnQueryEntitlementsCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDF3C8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryEntitlementsCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryEntitlementsCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryEntitlementsCallbackInternal))]
	[Token(Token = "0x600192B")]
	[Address(RVA = "0x1BA637C", Offset = "0x1BA237C", Length = "0xB4")]
	public static void EntryPoint(ref QueryEntitlementsCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDF588]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<QueryEntitlementsCallbackInfoInternal, System.__Canon, QueryEntitlementsCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
