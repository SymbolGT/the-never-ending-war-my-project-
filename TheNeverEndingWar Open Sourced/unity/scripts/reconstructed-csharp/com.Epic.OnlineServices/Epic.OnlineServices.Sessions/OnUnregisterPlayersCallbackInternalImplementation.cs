using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000162")]
internal static class OnUnregisterPlayersCallbackInternalImplementation
{
	[Token(Token = "0x400048E")]
	private static OnUnregisterPlayersCallbackInternal s_Delegate;

	[Token(Token = "0x17000132")]
	public static OnUnregisterPlayersCallbackInternal Delegate
	{
		[Token(Token = "0x60007CB")]
		[Address(RVA = "0x1B5A610", Offset = "0x1B56610", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDC7E8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnUnregisterPlayersCallbackInternal result = (OnUnregisterPlayersCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDC7F8]
				object obj5 = 0;
				object obj6 = default;
				OnUnregisterPlayersCallbackInternal onUnregisterPlayersCallbackInternal = new OnUnregisterPlayersCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDC7F0]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onUnregisterPlayersCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnUnregisterPlayersCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnUnregisterPlayersCallbackInternal))]
	[Token(Token = "0x60007CC")]
	[Address(RVA = "0x1B5A55C", Offset = "0x1B5655C", Length = "0xB4")]
	public static void EntryPoint(ref UnregisterPlayersCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDC7E0]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<UnregisterPlayersCallbackInfoInternal, System.__Canon, UnregisterPlayersCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
