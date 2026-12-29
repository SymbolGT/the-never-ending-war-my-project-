using System;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000658")]
internal static class OnRequestToJoinRejectedCallbackInternalImplementation
{
	[Token(Token = "0x4001143")]
	private static OnRequestToJoinRejectedCallbackInternal s_Delegate;

	[Token(Token = "0x17000669")]
	public static OnRequestToJoinRejectedCallbackInternal Delegate
	{
		[Token(Token = "0x6001ABE")]
		[Address(RVA = "0x1BA9BE8", Offset = "0x1BA5BE8", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDF800]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnRequestToJoinRejectedCallbackInternal result = (OnRequestToJoinRejectedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDF810]
				object obj5 = 0;
				object obj6 = default;
				OnRequestToJoinRejectedCallbackInternal onRequestToJoinRejectedCallbackInternal = new OnRequestToJoinRejectedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDF808]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onRequestToJoinRejectedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnRequestToJoinRejectedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnRequestToJoinRejectedCallbackInternal))]
	[Token(Token = "0x6001ABF")]
	[Address(RVA = "0x1BAD31C", Offset = "0x1BA931C", Length = "0xB4")]
	public static void EntryPoint(ref OnRequestToJoinRejectedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDF9B0]
		object obj = 0;
		if (Helper.TryGetCallback<OnRequestToJoinRejectedCallbackInfoInternal, System.__Canon, OnRequestToJoinRejectedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
