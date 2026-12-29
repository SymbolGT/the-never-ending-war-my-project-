using System;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000650")]
internal static class OnRequestToJoinAcceptedCallbackInternalImplementation
{
	[Token(Token = "0x400113B")]
	private static OnRequestToJoinAcceptedCallbackInternal s_Delegate;

	[Token(Token = "0x17000663")]
	public static OnRequestToJoinAcceptedCallbackInternal Delegate
	{
		[Token(Token = "0x6001AA0")]
		[Address(RVA = "0x1BA9770", Offset = "0x1BA5770", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDF7C0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnRequestToJoinAcceptedCallbackInternal result = (OnRequestToJoinAcceptedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDF7D0]
				object obj5 = 0;
				object obj6 = default;
				OnRequestToJoinAcceptedCallbackInternal onRequestToJoinAcceptedCallbackInternal = new OnRequestToJoinAcceptedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDF7C8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onRequestToJoinAcceptedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnRequestToJoinAcceptedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnRequestToJoinAcceptedCallbackInternal))]
	[Token(Token = "0x6001AA1")]
	[Address(RVA = "0x1BACA40", Offset = "0x1BA8A40", Length = "0xB4")]
	public static void EntryPoint(ref OnRequestToJoinAcceptedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDF970]
		object obj = 0;
		if (Helper.TryGetCallback<OnRequestToJoinAcceptedCallbackInfoInternal, System.__Canon, OnRequestToJoinAcceptedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
