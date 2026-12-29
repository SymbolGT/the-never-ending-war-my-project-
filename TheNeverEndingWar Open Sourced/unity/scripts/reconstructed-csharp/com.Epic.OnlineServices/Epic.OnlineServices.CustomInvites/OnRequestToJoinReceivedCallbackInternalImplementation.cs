using System;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000655")]
internal static class OnRequestToJoinReceivedCallbackInternalImplementation
{
	[Token(Token = "0x4001142")]
	private static OnRequestToJoinReceivedCallbackInternal s_Delegate;

	[Token(Token = "0x17000668")]
	public static OnRequestToJoinReceivedCallbackInternal Delegate
	{
		[Token(Token = "0x6001AB4")]
		[Address(RVA = "0x1BA99AC", Offset = "0x1BA59AC", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDF7E0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnRequestToJoinReceivedCallbackInternal result = (OnRequestToJoinReceivedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDF7F0]
				object obj5 = 0;
				object obj6 = default;
				OnRequestToJoinReceivedCallbackInternal onRequestToJoinReceivedCallbackInternal = new OnRequestToJoinReceivedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDF7E8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onRequestToJoinReceivedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnRequestToJoinReceivedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnRequestToJoinReceivedCallbackInternal))]
	[Token(Token = "0x6001AB5")]
	[Address(RVA = "0x1BACF48", Offset = "0x1BA8F48", Length = "0xB4")]
	public static void EntryPoint(ref RequestToJoinReceivedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDF998]
		object obj = 0;
		if (Helper.TryGetCallback<RequestToJoinReceivedCallbackInfoInternal, System.__Canon, RequestToJoinReceivedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
