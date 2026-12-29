using System;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002E1")]
internal static class OnJoinRoomCallbackInternalImplementation
{
	[Token(Token = "0x4000887")]
	private static OnJoinRoomCallbackInternal s_Delegate;

	[Token(Token = "0x170002DB")]
	public static OnJoinRoomCallbackInternal Delegate
	{
		[Token(Token = "0x6000DA2")]
		[Address(RVA = "0x1B72FD0", Offset = "0x1B6EFD0", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDD668]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnJoinRoomCallbackInternal result = (OnJoinRoomCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDD678]
				object obj5 = 0;
				object obj6 = default;
				OnJoinRoomCallbackInternal onJoinRoomCallbackInternal = new OnJoinRoomCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDD670]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onJoinRoomCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnJoinRoomCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnJoinRoomCallbackInternal))]
	[Token(Token = "0x6000DA3")]
	[Address(RVA = "0x1B72F20", Offset = "0x1B6EF20", Length = "0xB0")]
	public static void EntryPoint(ref JoinRoomCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDD660]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<JoinRoomCallbackInfoInternal, System.__Canon, JoinRoomCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
