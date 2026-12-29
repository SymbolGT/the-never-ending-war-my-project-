using System;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000888")]
internal static class OnPeerConnectionInterruptedCallbackInternalImplementation
{
	[Token(Token = "0x40017E1")]
	private static OnPeerConnectionInterruptedCallbackInternal s_Delegate;

	[Token(Token = "0x170008E2")]
	public static OnPeerConnectionInterruptedCallbackInternal Delegate
	{
		[Token(Token = "0x600236B")]
		[Address(RVA = "0x1BCDD20", Offset = "0x1BC9D20", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE0BF8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnPeerConnectionInterruptedCallbackInternal result = (OnPeerConnectionInterruptedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE0C08]
				object obj5 = 0;
				object obj6 = default;
				OnPeerConnectionInterruptedCallbackInternal onPeerConnectionInterruptedCallbackInternal = new OnPeerConnectionInterruptedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE0C00]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onPeerConnectionInterruptedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnPeerConnectionInterruptedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnPeerConnectionInterruptedCallbackInternal))]
	[Token(Token = "0x600236C")]
	[Address(RVA = "0x1BD13B4", Offset = "0x1BCD3B4", Length = "0xB4")]
	public static void EntryPoint(ref OnPeerConnectionInterruptedInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CE0D80]
		object obj = 0;
		if (Helper.TryGetCallback<OnPeerConnectionInterruptedInfoInternal, System.__Canon, OnPeerConnectionInterruptedInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v57 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
