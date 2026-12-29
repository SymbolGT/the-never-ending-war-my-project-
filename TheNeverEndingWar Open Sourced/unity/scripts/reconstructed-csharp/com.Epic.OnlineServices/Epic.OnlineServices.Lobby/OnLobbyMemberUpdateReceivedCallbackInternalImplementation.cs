using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004B0")]
internal static class OnLobbyMemberUpdateReceivedCallbackInternalImplementation
{
	[Token(Token = "0x4000D22")]
	private static OnLobbyMemberUpdateReceivedCallbackInternal s_Delegate;

	[Token(Token = "0x170004AC")]
	public static OnLobbyMemberUpdateReceivedCallbackInternal Delegate
	{
		[Token(Token = "0x6001474")]
		[Address(RVA = "0x1B88C18", Offset = "0x1B84C18", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDE440]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnLobbyMemberUpdateReceivedCallbackInternal result = (OnLobbyMemberUpdateReceivedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDE450]
				object obj5 = 0;
				object obj6 = default;
				OnLobbyMemberUpdateReceivedCallbackInternal onLobbyMemberUpdateReceivedCallbackInternal = new OnLobbyMemberUpdateReceivedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDE448]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onLobbyMemberUpdateReceivedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnLobbyMemberUpdateReceivedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnLobbyMemberUpdateReceivedCallbackInternal))]
	[Token(Token = "0x6001475")]
	[Address(RVA = "0x1B928B4", Offset = "0x1B8E8B4", Length = "0xB4")]
	public static void EntryPoint(ref LobbyMemberUpdateReceivedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDE950]
		object obj = 0;
		if (Helper.TryGetCallback<LobbyMemberUpdateReceivedCallbackInfoInternal, System.__Canon, LobbyMemberUpdateReceivedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
