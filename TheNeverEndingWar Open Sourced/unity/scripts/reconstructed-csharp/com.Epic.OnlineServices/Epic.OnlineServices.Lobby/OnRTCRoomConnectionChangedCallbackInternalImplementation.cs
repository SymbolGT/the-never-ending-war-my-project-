using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004BC")]
internal static class OnRTCRoomConnectionChangedCallbackInternalImplementation
{
	[Token(Token = "0x4000D26")]
	private static OnRTCRoomConnectionChangedCallbackInternal s_Delegate;

	[Token(Token = "0x170004B0")]
	public static OnRTCRoomConnectionChangedCallbackInternal Delegate
	{
		[Token(Token = "0x600149C")]
		[Address(RVA = "0x1B890A4", Offset = "0x1B850A4", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDE480]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnRTCRoomConnectionChangedCallbackInternal result = (OnRTCRoomConnectionChangedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDE490]
				object obj5 = 0;
				object obj6 = default;
				OnRTCRoomConnectionChangedCallbackInternal onRTCRoomConnectionChangedCallbackInternal = new OnRTCRoomConnectionChangedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDE488]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onRTCRoomConnectionChangedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnRTCRoomConnectionChangedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnRTCRoomConnectionChangedCallbackInternal))]
	[Token(Token = "0x600149D")]
	[Address(RVA = "0x1B937FC", Offset = "0x1B8F7FC", Length = "0xB0")]
	public static void EntryPoint(ref RTCRoomConnectionChangedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDE9B0]
		object obj = 0;
		if (Helper.TryGetCallback<RTCRoomConnectionChangedCallbackInfoInternal, System.__Canon, RTCRoomConnectionChangedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
