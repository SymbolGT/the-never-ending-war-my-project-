using System;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000883")]
internal static class OnPeerConnectionEstablishedCallbackInternalImplementation
{
	[Token(Token = "0x40017D4")]
	private static OnPeerConnectionEstablishedCallbackInternal s_Delegate;

	[Token(Token = "0x170008DA")]
	public static OnPeerConnectionEstablishedCallbackInternal Delegate
	{
		[Token(Token = "0x6002351")]
		[Address(RVA = "0x1BCDA10", Offset = "0x1BC9A10", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE0BD0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnPeerConnectionEstablishedCallbackInternal result = (OnPeerConnectionEstablishedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE0BE0]
				object obj5 = 0;
				object obj6 = default;
				OnPeerConnectionEstablishedCallbackInternal onPeerConnectionEstablishedCallbackInternal = new OnPeerConnectionEstablishedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE0BD8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onPeerConnectionEstablishedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnPeerConnectionEstablishedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnPeerConnectionEstablishedCallbackInternal))]
	[Token(Token = "0x6002352")]
	[Address(RVA = "0x1BD0DE8", Offset = "0x1BCCDE8", Length = "0xB4")]
	public static void EntryPoint(ref OnPeerConnectionEstablishedInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CE0D58]
		object obj = 0;
		if (Helper.TryGetCallback<OnPeerConnectionEstablishedInfoInternal, System.__Canon, OnPeerConnectionEstablishedInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v58 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
