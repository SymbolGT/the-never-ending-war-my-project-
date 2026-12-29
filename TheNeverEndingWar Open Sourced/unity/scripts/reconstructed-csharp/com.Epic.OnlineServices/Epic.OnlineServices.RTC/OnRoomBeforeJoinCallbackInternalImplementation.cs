using System;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002EA")]
internal static class OnRoomBeforeJoinCallbackInternalImplementation
{
	[Token(Token = "0x400088A")]
	private static OnRoomBeforeJoinCallbackInternal s_Delegate;

	[Token(Token = "0x170002DE")]
	public static OnRoomBeforeJoinCallbackInternal Delegate
	{
		[Token(Token = "0x6000DC0")]
		[Address(RVA = "0x1B73D64", Offset = "0x1B6FD64", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDD6F8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnRoomBeforeJoinCallbackInternal result = (OnRoomBeforeJoinCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDD708]
				object obj5 = 0;
				object obj6 = default;
				OnRoomBeforeJoinCallbackInternal onRoomBeforeJoinCallbackInternal = new OnRoomBeforeJoinCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDD700]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onRoomBeforeJoinCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnRoomBeforeJoinCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnRoomBeforeJoinCallbackInternal))]
	[Token(Token = "0x6000DC1")]
	[Address(RVA = "0x1B73CB0", Offset = "0x1B6FCB0", Length = "0xB4")]
	public static void EntryPoint(ref RoomBeforeJoinCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDD6F0]
		object obj = 0;
		if (Helper.TryGetCallback<RoomBeforeJoinCallbackInfoInternal, System.__Canon, RoomBeforeJoinCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
