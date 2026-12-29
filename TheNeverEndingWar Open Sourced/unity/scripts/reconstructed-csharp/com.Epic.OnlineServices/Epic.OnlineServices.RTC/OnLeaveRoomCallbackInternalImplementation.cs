using System;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002E4")]
internal static class OnLeaveRoomCallbackInternalImplementation
{
	[Token(Token = "0x4000888")]
	private static OnLeaveRoomCallbackInternal s_Delegate;

	[Token(Token = "0x170002DC")]
	public static OnLeaveRoomCallbackInternal Delegate
	{
		[Token(Token = "0x6000DAC")]
		[Address(RVA = "0x1B73454", Offset = "0x1B6F454", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDD698]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnLeaveRoomCallbackInternal result = (OnLeaveRoomCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDD6A8]
				object obj5 = 0;
				object obj6 = default;
				OnLeaveRoomCallbackInternal onLeaveRoomCallbackInternal = new OnLeaveRoomCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDD6A0]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onLeaveRoomCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnLeaveRoomCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnLeaveRoomCallbackInternal))]
	[Token(Token = "0x6000DAD")]
	[Address(RVA = "0x1B733A4", Offset = "0x1B6F3A4", Length = "0xB0")]
	public static void EntryPoint(ref LeaveRoomCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDD690]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<LeaveRoomCallbackInfoInternal, System.__Canon, LeaveRoomCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
