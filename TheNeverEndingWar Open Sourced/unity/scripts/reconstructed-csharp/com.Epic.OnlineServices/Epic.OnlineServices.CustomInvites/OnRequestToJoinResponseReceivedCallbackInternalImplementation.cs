using System;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x200065D")]
internal static class OnRequestToJoinResponseReceivedCallbackInternalImplementation
{
	[Token(Token = "0x400114A")]
	private static OnRequestToJoinResponseReceivedCallbackInternal s_Delegate;

	[Token(Token = "0x1700066E")]
	public static OnRequestToJoinResponseReceivedCallbackInternal Delegate
	{
		[Token(Token = "0x6001AD2")]
		[Address(RVA = "0x1BA9E24", Offset = "0x1BA5E24", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDF820]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnRequestToJoinResponseReceivedCallbackInternal result = (OnRequestToJoinResponseReceivedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDF830]
				object obj5 = 0;
				object obj6 = default;
				OnRequestToJoinResponseReceivedCallbackInternal onRequestToJoinResponseReceivedCallbackInternal = new OnRequestToJoinResponseReceivedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDF828]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onRequestToJoinResponseReceivedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnRequestToJoinResponseReceivedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnRequestToJoinResponseReceivedCallbackInternal))]
	[Token(Token = "0x6001AD3")]
	[Address(RVA = "0x1BAD824", Offset = "0x1BA9824", Length = "0xB0")]
	public static void EntryPoint(ref RequestToJoinResponseReceivedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDF9D8]
		object obj = 0;
		if (Helper.TryGetCallback<RequestToJoinResponseReceivedCallbackInfoInternal, System.__Canon, RequestToJoinResponseReceivedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
