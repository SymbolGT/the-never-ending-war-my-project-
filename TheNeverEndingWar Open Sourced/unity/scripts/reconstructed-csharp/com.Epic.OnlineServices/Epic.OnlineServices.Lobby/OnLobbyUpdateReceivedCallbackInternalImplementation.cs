using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004B3")]
internal static class OnLobbyUpdateReceivedCallbackInternalImplementation
{
	[Token(Token = "0x4000D23")]
	private static OnLobbyUpdateReceivedCallbackInternal s_Delegate;

	[Token(Token = "0x170004AD")]
	public static OnLobbyUpdateReceivedCallbackInternal Delegate
	{
		[Token(Token = "0x600147E")]
		[Address(RVA = "0x1B88E54", Offset = "0x1B84E54", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDE460]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnLobbyUpdateReceivedCallbackInternal result = (OnLobbyUpdateReceivedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDE470]
				object obj5 = 0;
				object obj6 = default;
				OnLobbyUpdateReceivedCallbackInternal onLobbyUpdateReceivedCallbackInternal = new OnLobbyUpdateReceivedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDE468]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onLobbyUpdateReceivedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnLobbyUpdateReceivedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnLobbyUpdateReceivedCallbackInternal))]
	[Token(Token = "0x600147F")]
	[Address(RVA = "0x1B92C88", Offset = "0x1B8EC88", Length = "0xAC")]
	public static void EntryPoint(ref LobbyUpdateReceivedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDE968]
		object obj = 0;
		if (Helper.TryGetCallback<LobbyUpdateReceivedCallbackInfoInternal, System.__Canon, LobbyUpdateReceivedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v54 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
