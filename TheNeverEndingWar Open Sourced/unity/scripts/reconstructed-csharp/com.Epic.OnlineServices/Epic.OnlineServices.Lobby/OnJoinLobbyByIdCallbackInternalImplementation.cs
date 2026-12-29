using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200048F")]
internal static class OnJoinLobbyByIdCallbackInternalImplementation
{
	[Token(Token = "0x4000D17")]
	private static OnJoinLobbyByIdCallbackInternal s_Delegate;

	[Token(Token = "0x170004A1")]
	public static OnJoinLobbyByIdCallbackInternal Delegate
	{
		[Token(Token = "0x6001406")]
		[Address(RVA = "0x1B8A568", Offset = "0x1B86568", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDE550]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnJoinLobbyByIdCallbackInternal result = (OnJoinLobbyByIdCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDE560]
				object obj5 = 0;
				object obj6 = default;
				OnJoinLobbyByIdCallbackInternal onJoinLobbyByIdCallbackInternal = new OnJoinLobbyByIdCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDE558]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onJoinLobbyByIdCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnJoinLobbyByIdCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnJoinLobbyByIdCallbackInternal))]
	[Token(Token = "0x6001407")]
	[Address(RVA = "0x1B8FEA8", Offset = "0x1B8BEA8", Length = "0xB4")]
	public static void EntryPoint(ref JoinLobbyByIdCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDE848]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<JoinLobbyByIdCallbackInfoInternal, System.__Canon, JoinLobbyByIdCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
