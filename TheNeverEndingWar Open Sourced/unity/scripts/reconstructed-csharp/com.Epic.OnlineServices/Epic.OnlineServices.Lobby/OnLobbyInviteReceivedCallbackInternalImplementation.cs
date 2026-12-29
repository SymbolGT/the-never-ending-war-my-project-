using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004A7")]
internal static class OnLobbyInviteReceivedCallbackInternalImplementation
{
	[Token(Token = "0x4000D1F")]
	private static OnLobbyInviteReceivedCallbackInternal s_Delegate;

	[Token(Token = "0x170004A9")]
	public static OnLobbyInviteReceivedCallbackInternal Delegate
	{
		[Token(Token = "0x6001456")]
		[Address(RVA = "0x1B88564", Offset = "0x1B84564", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDE3E0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnLobbyInviteReceivedCallbackInternal result = (OnLobbyInviteReceivedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDE3F0]
				object obj5 = 0;
				object obj6 = default;
				OnLobbyInviteReceivedCallbackInternal onLobbyInviteReceivedCallbackInternal = new OnLobbyInviteReceivedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDE3E8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onLobbyInviteReceivedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnLobbyInviteReceivedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnLobbyInviteReceivedCallbackInternal))]
	[Token(Token = "0x6001457")]
	[Address(RVA = "0x1B91D44", Offset = "0x1B8DD44", Length = "0xB0")]
	public static void EntryPoint(ref LobbyInviteReceivedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDE908]
		object obj = 0;
		if (Helper.TryGetCallback<LobbyInviteReceivedCallbackInfoInternal, System.__Canon, LobbyInviteReceivedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
