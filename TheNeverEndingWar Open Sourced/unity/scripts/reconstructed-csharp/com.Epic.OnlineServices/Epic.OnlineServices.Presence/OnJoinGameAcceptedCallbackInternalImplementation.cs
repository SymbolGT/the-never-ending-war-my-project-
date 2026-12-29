using System;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000329")]
internal static class OnJoinGameAcceptedCallbackInternalImplementation
{
	[Token(Token = "0x4000934")]
	private static OnJoinGameAcceptedCallbackInternal s_Delegate;

	[Token(Token = "0x17000325")]
	public static OnJoinGameAcceptedCallbackInternal Delegate
	{
		[Token(Token = "0x6000EB4")]
		[Address(RVA = "0x1B77C98", Offset = "0x1B73C98", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDD950]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnJoinGameAcceptedCallbackInternal result = (OnJoinGameAcceptedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDD960]
				object obj5 = 0;
				object obj6 = default;
				OnJoinGameAcceptedCallbackInternal onJoinGameAcceptedCallbackInternal = new OnJoinGameAcceptedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDD958]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onJoinGameAcceptedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnJoinGameAcceptedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnJoinGameAcceptedCallbackInternal))]
	[Token(Token = "0x6000EB5")]
	[Address(RVA = "0x1B77BE8", Offset = "0x1B73BE8", Length = "0xB0")]
	public static void EntryPoint(ref JoinGameAcceptedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDD948]
		object obj = 0;
		if (Helper.TryGetCallback<JoinGameAcceptedCallbackInfoInternal, System.__Canon, JoinGameAcceptedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
