using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200049E")]
internal static class OnLeaveLobbyRequestedCallbackInternalImplementation
{
	[Token(Token = "0x4000D1C")]
	private static OnLeaveLobbyRequestedCallbackInternal s_Delegate;

	[Token(Token = "0x170004A6")]
	public static OnLeaveLobbyRequestedCallbackInternal Delegate
	{
		[Token(Token = "0x6001438")]
		[Address(RVA = "0x1B880EC", Offset = "0x1B840EC", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDE3A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnLeaveLobbyRequestedCallbackInternal result = (OnLeaveLobbyRequestedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDE3B0]
				object obj5 = 0;
				object obj6 = default;
				OnLeaveLobbyRequestedCallbackInternal onLeaveLobbyRequestedCallbackInternal = new OnLeaveLobbyRequestedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDE3A8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onLeaveLobbyRequestedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnLeaveLobbyRequestedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnLeaveLobbyRequestedCallbackInternal))]
	[Token(Token = "0x6001439")]
	[Address(RVA = "0x1B911CC", Offset = "0x1B8D1CC", Length = "0xB4")]
	public static void EntryPoint(ref LeaveLobbyRequestedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDE8C0]
		object obj = 0;
		if (Helper.TryGetCallback<LeaveLobbyRequestedCallbackInfoInternal, System.__Canon, LeaveLobbyRequestedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
