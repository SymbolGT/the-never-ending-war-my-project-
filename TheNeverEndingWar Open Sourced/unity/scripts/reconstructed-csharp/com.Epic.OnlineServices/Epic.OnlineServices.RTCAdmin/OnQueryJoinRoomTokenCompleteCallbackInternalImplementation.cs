using System;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002B3")]
internal static class OnQueryJoinRoomTokenCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40007F8")]
	private static OnQueryJoinRoomTokenCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x17000298")]
	public static OnQueryJoinRoomTokenCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6000CD6")]
		[Address(RVA = "0x1B702A0", Offset = "0x1B6C2A0", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDD490]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryJoinRoomTokenCompleteCallbackInternal result = (OnQueryJoinRoomTokenCompleteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDD4A0]
				object obj5 = 0;
				object obj6 = default;
				OnQueryJoinRoomTokenCompleteCallbackInternal onQueryJoinRoomTokenCompleteCallbackInternal = new OnQueryJoinRoomTokenCompleteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDD498]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryJoinRoomTokenCompleteCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryJoinRoomTokenCompleteCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryJoinRoomTokenCompleteCallbackInternal))]
	[Token(Token = "0x6000CD7")]
	[Address(RVA = "0x1B701F0", Offset = "0x1B6C1F0", Length = "0xB0")]
	public static void EntryPoint(ref QueryJoinRoomTokenCompleteCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDD488]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<QueryJoinRoomTokenCompleteCallbackInfoInternal, System.__Canon, QueryJoinRoomTokenCompleteCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
