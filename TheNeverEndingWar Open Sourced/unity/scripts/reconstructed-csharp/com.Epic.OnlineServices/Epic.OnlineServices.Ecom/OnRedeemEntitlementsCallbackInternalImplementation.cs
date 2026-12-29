using System;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005FA")]
internal static class OnRedeemEntitlementsCallbackInternalImplementation
{
	[Token(Token = "0x400106D")]
	private static OnRedeemEntitlementsCallbackInternal s_Delegate;

	[Token(Token = "0x17000608")]
	public static OnRedeemEntitlementsCallbackInternal Delegate
	{
		[Token(Token = "0x600195C")]
		[Address(RVA = "0x1BA5038", Offset = "0x1BA1038", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDF460]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnRedeemEntitlementsCallbackInternal result = (OnRedeemEntitlementsCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDF470]
				object obj5 = 0;
				object obj6 = default;
				OnRedeemEntitlementsCallbackInternal onRedeemEntitlementsCallbackInternal = new OnRedeemEntitlementsCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDF468]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onRedeemEntitlementsCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnRedeemEntitlementsCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnRedeemEntitlementsCallbackInternal))]
	[Token(Token = "0x600195D")]
	[Address(RVA = "0x1BA7694", Offset = "0x1BA3694", Length = "0xB0")]
	public static void EntryPoint(ref RedeemEntitlementsCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDF600]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<RedeemEntitlementsCallbackInfoInternal, System.__Canon, RedeemEntitlementsCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
