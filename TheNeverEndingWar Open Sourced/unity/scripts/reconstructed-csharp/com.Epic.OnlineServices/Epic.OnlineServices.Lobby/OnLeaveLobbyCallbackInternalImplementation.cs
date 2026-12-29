using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200049B")]
internal static class OnLeaveLobbyCallbackInternalImplementation
{
	[Token(Token = "0x4000D1B")]
	private static OnLeaveLobbyCallbackInternal s_Delegate;

	[Token(Token = "0x170004A5")]
	public static OnLeaveLobbyCallbackInternal Delegate
	{
		[Token(Token = "0x600142E")]
		[Address(RVA = "0x1B8AC08", Offset = "0x1B86C08", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDE5B0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnLeaveLobbyCallbackInternal result = (OnLeaveLobbyCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDE5C0]
				object obj5 = 0;
				object obj6 = default;
				OnLeaveLobbyCallbackInternal onLeaveLobbyCallbackInternal = new OnLeaveLobbyCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDE5B8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onLeaveLobbyCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnLeaveLobbyCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnLeaveLobbyCallbackInternal))]
	[Token(Token = "0x600142F")]
	[Address(RVA = "0x1B90DF8", Offset = "0x1B8CDF8", Length = "0xB4")]
	public static void EntryPoint(ref LeaveLobbyCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDE8A8]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<LeaveLobbyCallbackInfoInternal, System.__Canon, LeaveLobbyCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
