using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200013E")]
internal static class OnJoinSessionAcceptedCallbackInternalImplementation
{
	[Token(Token = "0x4000482")]
	private static OnJoinSessionAcceptedCallbackInternal s_Delegate;

	[Token(Token = "0x17000126")]
	public static OnJoinSessionAcceptedCallbackInternal Delegate
	{
		[Token(Token = "0x6000753")]
		[Address(RVA = "0x1B56FE0", Offset = "0x1B52FE0", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDC5A8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnJoinSessionAcceptedCallbackInternal result = (OnJoinSessionAcceptedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDC5B8]
				object obj5 = 0;
				object obj6 = default;
				OnJoinSessionAcceptedCallbackInternal onJoinSessionAcceptedCallbackInternal = new OnJoinSessionAcceptedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDC5B0]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onJoinSessionAcceptedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnJoinSessionAcceptedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnJoinSessionAcceptedCallbackInternal))]
	[Token(Token = "0x6000754")]
	[Address(RVA = "0x1B56F2C", Offset = "0x1B52F2C", Length = "0xB4")]
	public static void EntryPoint(ref JoinSessionAcceptedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDC5A0]
		object obj = 0;
		if (Helper.TryGetCallback<JoinSessionAcceptedCallbackInfoInternal, System.__Canon, JoinSessionAcceptedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
