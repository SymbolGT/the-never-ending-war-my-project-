using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000472")]
internal static class LobbySearchOnFindCallbackInternalImplementation
{
	[Token(Token = "0x4000CF0")]
	private static LobbySearchOnFindCallbackInternal s_Delegate;

	[Token(Token = "0x1700048D")]
	public static LobbySearchOnFindCallbackInternal Delegate
	{
		[Token(Token = "0x60013A8")]
		[Address(RVA = "0x1B8DC0C", Offset = "0x1B89C0C", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDE748]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			LobbySearchOnFindCallbackInternal result = (LobbySearchOnFindCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDE758]
				object obj5 = 0;
				object obj6 = default;
				LobbySearchOnFindCallbackInternal lobbySearchOnFindCallbackInternal = new LobbySearchOnFindCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDE750]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = lobbySearchOnFindCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (LobbySearchOnFindCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(LobbySearchOnFindCallbackInternal))]
	[Token(Token = "0x60013A9")]
	[Address(RVA = "0x1B8E754", Offset = "0x1B8A754", Length = "0xAC")]
	public static void EntryPoint(ref LobbySearchFindCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDE780]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<LobbySearchFindCallbackInfoInternal, System.__Canon, LobbySearchFindCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v54 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
