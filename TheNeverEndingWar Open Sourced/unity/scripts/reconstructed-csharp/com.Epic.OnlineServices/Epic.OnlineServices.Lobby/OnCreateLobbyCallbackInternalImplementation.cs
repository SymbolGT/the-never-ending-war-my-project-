using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000483")]
internal static class OnCreateLobbyCallbackInternalImplementation
{
	[Token(Token = "0x4000D13")]
	private static OnCreateLobbyCallbackInternal s_Delegate;

	[Token(Token = "0x1700049D")]
	public static OnCreateLobbyCallbackInternal Delegate
	{
		[Token(Token = "0x60013DE")]
		[Address(RVA = "0x1B8979C", Offset = "0x1B8579C", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDE4C8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnCreateLobbyCallbackInternal result = (OnCreateLobbyCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDE4D8]
				object obj5 = 0;
				object obj6 = default;
				OnCreateLobbyCallbackInternal onCreateLobbyCallbackInternal = new OnCreateLobbyCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDE4D0]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onCreateLobbyCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnCreateLobbyCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnCreateLobbyCallbackInternal))]
	[Token(Token = "0x60013DF")]
	[Address(RVA = "0x1B8EF5C", Offset = "0x1B8AF5C", Length = "0xB4")]
	public static void EntryPoint(ref CreateLobbyCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDE7E8]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<CreateLobbyCallbackInfoInternal, System.__Canon, CreateLobbyCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
