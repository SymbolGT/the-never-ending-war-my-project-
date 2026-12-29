using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004AD")]
internal static class OnLobbyMemberStatusReceivedCallbackInternalImplementation
{
	[Token(Token = "0x4000D21")]
	private static OnLobbyMemberStatusReceivedCallbackInternal s_Delegate;

	[Token(Token = "0x170004AB")]
	public static OnLobbyMemberStatusReceivedCallbackInternal Delegate
	{
		[Token(Token = "0x600146A")]
		[Address(RVA = "0x1B889DC", Offset = "0x1B849DC", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDE420]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnLobbyMemberStatusReceivedCallbackInternal result = (OnLobbyMemberStatusReceivedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDE430]
				object obj5 = 0;
				object obj6 = default;
				OnLobbyMemberStatusReceivedCallbackInternal onLobbyMemberStatusReceivedCallbackInternal = new OnLobbyMemberStatusReceivedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDE428]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onLobbyMemberStatusReceivedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnLobbyMemberStatusReceivedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnLobbyMemberStatusReceivedCallbackInternal))]
	[Token(Token = "0x600146B")]
	[Address(RVA = "0x1B924E4", Offset = "0x1B8E4E4", Length = "0xB0")]
	public static void EntryPoint(ref LobbyMemberStatusReceivedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDE938]
		object obj = 0;
		if (Helper.TryGetCallback<LobbyMemberStatusReceivedCallbackInfoInternal, System.__Canon, LobbyMemberStatusReceivedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
