using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000495")]
internal static class OnJoinRTCRoomCallbackInternalImplementation
{
	[Token(Token = "0x4000D19")]
	private static OnJoinRTCRoomCallbackInternal s_Delegate;

	[Token(Token = "0x170004A3")]
	public static OnJoinRTCRoomCallbackInternal Delegate
	{
		[Token(Token = "0x600141A")]
		[Address(RVA = "0x1B8A79C", Offset = "0x1B8679C", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDE570]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnJoinRTCRoomCallbackInternal result = (OnJoinRTCRoomCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDE580]
				object obj5 = 0;
				object obj6 = default;
				OnJoinRTCRoomCallbackInternal onJoinRTCRoomCallbackInternal = new OnJoinRTCRoomCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDE578]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onJoinRTCRoomCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnJoinRTCRoomCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnJoinRTCRoomCallbackInternal))]
	[Token(Token = "0x600141B")]
	[Address(RVA = "0x1B90650", Offset = "0x1B8C650", Length = "0xB4")]
	public static void EntryPoint(ref JoinRTCRoomCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDE878]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<JoinRTCRoomCallbackInfoInternal, System.__Canon, JoinRTCRoomCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
