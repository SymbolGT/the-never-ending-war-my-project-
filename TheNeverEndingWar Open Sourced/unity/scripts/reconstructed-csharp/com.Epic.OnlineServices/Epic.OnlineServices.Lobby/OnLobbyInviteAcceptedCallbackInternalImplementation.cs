using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004A4")]
internal static class OnLobbyInviteAcceptedCallbackInternalImplementation
{
	[Token(Token = "0x4000D1E")]
	private static OnLobbyInviteAcceptedCallbackInternal s_Delegate;

	[Token(Token = "0x170004A8")]
	public static OnLobbyInviteAcceptedCallbackInternal Delegate
	{
		[Token(Token = "0x600144C")]
		[Address(RVA = "0x1B88328", Offset = "0x1B84328", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDE3C0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnLobbyInviteAcceptedCallbackInternal result = (OnLobbyInviteAcceptedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDE3D0]
				object obj5 = 0;
				object obj6 = default;
				OnLobbyInviteAcceptedCallbackInternal onLobbyInviteAcceptedCallbackInternal = new OnLobbyInviteAcceptedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDE3C8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onLobbyInviteAcceptedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnLobbyInviteAcceptedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnLobbyInviteAcceptedCallbackInternal))]
	[Token(Token = "0x600144D")]
	[Address(RVA = "0x1B91974", Offset = "0x1B8D974", Length = "0xB0")]
	public static void EntryPoint(ref LobbyInviteAcceptedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDE8F0]
		object obj = 0;
		if (Helper.TryGetCallback<LobbyInviteAcceptedCallbackInfoInternal, System.__Canon, LobbyInviteAcceptedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
