using System;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x200063D")]
internal static class OnAcceptRequestToJoinCallbackInternalImplementation
{
	[Token(Token = "0x4001122")]
	private static OnAcceptRequestToJoinCallbackInternal s_Delegate;

	[Token(Token = "0x17000652")]
	public static OnAcceptRequestToJoinCallbackInternal Delegate
	{
		[Token(Token = "0x6001A52")]
		[Address(RVA = "0x1BA8E80", Offset = "0x1BA4E80", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDF740]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnAcceptRequestToJoinCallbackInternal result = (OnAcceptRequestToJoinCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDF750]
				object obj5 = 0;
				object obj6 = default;
				OnAcceptRequestToJoinCallbackInternal onAcceptRequestToJoinCallbackInternal = new OnAcceptRequestToJoinCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDF748]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onAcceptRequestToJoinCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnAcceptRequestToJoinCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnAcceptRequestToJoinCallbackInternal))]
	[Token(Token = "0x6001A53")]
	[Address(RVA = "0x1BAB3F8", Offset = "0x1BA73F8", Length = "0xB0")]
	public static void EntryPoint(ref AcceptRequestToJoinCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDF8D8]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<AcceptRequestToJoinCallbackInfoInternal, System.__Canon, AcceptRequestToJoinCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
