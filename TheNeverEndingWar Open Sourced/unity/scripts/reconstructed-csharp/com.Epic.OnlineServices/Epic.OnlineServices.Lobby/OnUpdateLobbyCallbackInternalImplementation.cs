using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004C8")]
internal static class OnUpdateLobbyCallbackInternalImplementation
{
	[Token(Token = "0x4000D2A")]
	private static OnUpdateLobbyCallbackInternal s_Delegate;

	[Token(Token = "0x170004B4")]
	public static OnUpdateLobbyCallbackInternal Delegate
	{
		[Token(Token = "0x60014C4")]
		[Address(RVA = "0x1B8C1E4", Offset = "0x1B881E4", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDE670]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnUpdateLobbyCallbackInternal result = (OnUpdateLobbyCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDE680]
				object obj5 = 0;
				object obj6 = default;
				OnUpdateLobbyCallbackInternal onUpdateLobbyCallbackInternal = new OnUpdateLobbyCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDE678]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onUpdateLobbyCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnUpdateLobbyCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnUpdateLobbyCallbackInternal))]
	[Token(Token = "0x60014C5")]
	[Address(RVA = "0x1B94748", Offset = "0x1B90748", Length = "0xB4")]
	public static void EntryPoint(ref UpdateLobbyCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDEA10]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<UpdateLobbyCallbackInfoInternal, System.__Canon, UpdateLobbyCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
