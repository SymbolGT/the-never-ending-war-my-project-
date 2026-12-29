using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004C5")]
internal static class OnSendLobbyNativeInviteRequestedCallbackInternalImplementation
{
	[Token(Token = "0x4000D29")]
	private static OnSendLobbyNativeInviteRequestedCallbackInternal s_Delegate;

	[Token(Token = "0x170004B3")]
	public static OnSendLobbyNativeInviteRequestedCallbackInternal Delegate
	{
		[Token(Token = "0x60014BA")]
		[Address(RVA = "0x1B892E0", Offset = "0x1B852E0", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDE4A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnSendLobbyNativeInviteRequestedCallbackInternal result = (OnSendLobbyNativeInviteRequestedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDE4B0]
				object obj5 = 0;
				object obj6 = default;
				OnSendLobbyNativeInviteRequestedCallbackInternal onSendLobbyNativeInviteRequestedCallbackInternal = new OnSendLobbyNativeInviteRequestedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDE4A8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onSendLobbyNativeInviteRequestedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnSendLobbyNativeInviteRequestedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnSendLobbyNativeInviteRequestedCallbackInternal))]
	[Token(Token = "0x60014BB")]
	[Address(RVA = "0x1B94374", Offset = "0x1B90374", Length = "0xB4")]
	public static void EntryPoint(ref SendLobbyNativeInviteRequestedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDE9F8]
		object obj = 0;
		if (Helper.TryGetCallback<SendLobbyNativeInviteRequestedCallbackInfoInternal, System.__Canon, SendLobbyNativeInviteRequestedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
