using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000486")]
internal static class OnDestroyLobbyCallbackInternalImplementation
{
	[Token(Token = "0x4000D14")]
	private static OnDestroyLobbyCallbackInternal s_Delegate;

	[Token(Token = "0x1700049E")]
	public static OnDestroyLobbyCallbackInternal Delegate
	{
		[Token(Token = "0x60013E8")]
		[Address(RVA = "0x1B89AA8", Offset = "0x1B85AA8", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDE4F0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnDestroyLobbyCallbackInternal result = (OnDestroyLobbyCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDE500]
				object obj5 = 0;
				object obj6 = default;
				OnDestroyLobbyCallbackInternal onDestroyLobbyCallbackInternal = new OnDestroyLobbyCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDE4F8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onDestroyLobbyCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnDestroyLobbyCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnDestroyLobbyCallbackInternal))]
	[Token(Token = "0x60013E9")]
	[Address(RVA = "0x1B8F330", Offset = "0x1B8B330", Length = "0xB4")]
	public static void EntryPoint(ref DestroyLobbyCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDE800]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<DestroyLobbyCallbackInfoInternal, System.__Canon, DestroyLobbyCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
