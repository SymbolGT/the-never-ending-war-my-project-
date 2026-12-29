using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004A1")]
internal static class OnLeaveRTCRoomCallbackInternalImplementation
{
	[Token(Token = "0x4000D1D")]
	private static OnLeaveRTCRoomCallbackInternal s_Delegate;

	[Token(Token = "0x170004A7")]
	public static OnLeaveRTCRoomCallbackInternal Delegate
	{
		[Token(Token = "0x6001442")]
		[Address(RVA = "0x1B8AE40", Offset = "0x1B86E40", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDE5D0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnLeaveRTCRoomCallbackInternal result = (OnLeaveRTCRoomCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDE5E0]
				object obj5 = 0;
				object obj6 = default;
				OnLeaveRTCRoomCallbackInternal onLeaveRTCRoomCallbackInternal = new OnLeaveRTCRoomCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDE5D8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onLeaveRTCRoomCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnLeaveRTCRoomCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnLeaveRTCRoomCallbackInternal))]
	[Token(Token = "0x6001443")]
	[Address(RVA = "0x1B915A0", Offset = "0x1B8D5A0", Length = "0xB4")]
	public static void EntryPoint(ref LeaveRTCRoomCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDE8D8]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<LeaveRTCRoomCallbackInfoInternal, System.__Canon, LeaveRTCRoomCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
