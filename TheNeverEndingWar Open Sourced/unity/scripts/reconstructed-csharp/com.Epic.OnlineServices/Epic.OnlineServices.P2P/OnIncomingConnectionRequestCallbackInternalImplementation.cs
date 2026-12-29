using System;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x2000879")]
internal static class OnIncomingConnectionRequestCallbackInternalImplementation
{
	[Token(Token = "0x40017BE")]
	private static OnIncomingConnectionRequestCallbackInternal s_Delegate;

	[Token(Token = "0x170008CC")]
	public static OnIncomingConnectionRequestCallbackInternal Delegate
	{
		[Token(Token = "0x6002321")]
		[Address(RVA = "0x1BCE030", Offset = "0x1BCA030", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE0C20]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnIncomingConnectionRequestCallbackInternal result = (OnIncomingConnectionRequestCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE0C30]
				object obj5 = 0;
				object obj6 = default;
				OnIncomingConnectionRequestCallbackInternal onIncomingConnectionRequestCallbackInternal = new OnIncomingConnectionRequestCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE0C28]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onIncomingConnectionRequestCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnIncomingConnectionRequestCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnIncomingConnectionRequestCallbackInternal))]
	[Token(Token = "0x6002322")]
	[Address(RVA = "0x1BD0314", Offset = "0x1BCC314", Length = "0xB4")]
	public static void EntryPoint(ref OnIncomingConnectionRequestInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CE0D00]
		object obj = 0;
		if (Helper.TryGetCallback<OnIncomingConnectionRequestInfoInternal, System.__Canon, OnIncomingConnectionRequestInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v57 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
