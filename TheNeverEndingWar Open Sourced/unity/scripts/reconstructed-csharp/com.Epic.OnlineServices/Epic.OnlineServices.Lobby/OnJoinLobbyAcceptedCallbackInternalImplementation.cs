using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200048C")]
internal static class OnJoinLobbyAcceptedCallbackInternalImplementation
{
	[Token(Token = "0x4000D16")]
	private static OnJoinLobbyAcceptedCallbackInternal s_Delegate;

	[Token(Token = "0x170004A0")]
	public static OnJoinLobbyAcceptedCallbackInternal Delegate
	{
		[Token(Token = "0x60013FC")]
		[Address(RVA = "0x1B87EB0", Offset = "0x1B83EB0", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDE380]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnJoinLobbyAcceptedCallbackInternal result = (OnJoinLobbyAcceptedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDE390]
				object obj5 = 0;
				object obj6 = default;
				OnJoinLobbyAcceptedCallbackInternal onJoinLobbyAcceptedCallbackInternal = new OnJoinLobbyAcceptedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDE388]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onJoinLobbyAcceptedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnJoinLobbyAcceptedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnJoinLobbyAcceptedCallbackInternal))]
	[Token(Token = "0x60013FD")]
	[Address(RVA = "0x1B8FAD4", Offset = "0x1B8BAD4", Length = "0xB4")]
	public static void EntryPoint(ref JoinLobbyAcceptedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDE830]
		object obj = 0;
		if (Helper.TryGetCallback<JoinLobbyAcceptedCallbackInfoInternal, System.__Canon, JoinLobbyAcceptedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
