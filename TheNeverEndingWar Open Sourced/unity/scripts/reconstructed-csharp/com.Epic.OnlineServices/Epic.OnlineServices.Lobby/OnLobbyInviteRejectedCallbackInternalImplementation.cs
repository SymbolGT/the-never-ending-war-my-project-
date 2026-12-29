using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004AA")]
internal static class OnLobbyInviteRejectedCallbackInternalImplementation
{
	[Token(Token = "0x4000D20")]
	private static OnLobbyInviteRejectedCallbackInternal s_Delegate;

	[Token(Token = "0x170004AA")]
	public static OnLobbyInviteRejectedCallbackInternal Delegate
	{
		[Token(Token = "0x6001460")]
		[Address(RVA = "0x1B887A0", Offset = "0x1B847A0", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDE400]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnLobbyInviteRejectedCallbackInternal result = (OnLobbyInviteRejectedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDE410]
				object obj5 = 0;
				object obj6 = default;
				OnLobbyInviteRejectedCallbackInternal onLobbyInviteRejectedCallbackInternal = new OnLobbyInviteRejectedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDE408]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onLobbyInviteRejectedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnLobbyInviteRejectedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnLobbyInviteRejectedCallbackInternal))]
	[Token(Token = "0x6001461")]
	[Address(RVA = "0x1B92114", Offset = "0x1B8E114", Length = "0xB0")]
	public static void EntryPoint(ref LobbyInviteRejectedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDE920]
		object obj = 0;
		if (Helper.TryGetCallback<LobbyInviteRejectedCallbackInfoInternal, System.__Canon, LobbyInviteRejectedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
