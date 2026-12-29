using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000492")]
internal static class OnJoinLobbyCallbackInternalImplementation
{
	[Token(Token = "0x4000D18")]
	private static OnJoinLobbyCallbackInternal s_Delegate;

	[Token(Token = "0x170004A2")]
	public static OnJoinLobbyCallbackInternal Delegate
	{
		[Token(Token = "0x6001410")]
		[Address(RVA = "0x1B8A330", Offset = "0x1B86330", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDE530]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnJoinLobbyCallbackInternal result = (OnJoinLobbyCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDE540]
				object obj5 = 0;
				object obj6 = default;
				OnJoinLobbyCallbackInternal onJoinLobbyCallbackInternal = new OnJoinLobbyCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDE538]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onJoinLobbyCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnJoinLobbyCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnJoinLobbyCallbackInternal))]
	[Token(Token = "0x6001411")]
	[Address(RVA = "0x1B9027C", Offset = "0x1B8C27C", Length = "0xB4")]
	public static void EntryPoint(ref JoinLobbyCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDE860]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<JoinLobbyCallbackInfoInternal, System.__Canon, JoinLobbyCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
