using System;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200087E")]
internal static class OnIncomingPacketQueueFullCallbackInternalImplementation
{
	[Token(Token = "0x40017C7")]
	private static OnIncomingPacketQueueFullCallbackInternal s_Delegate;

	[Token(Token = "0x170008D2")]
	public static OnIncomingPacketQueueFullCallbackInternal Delegate
	{
		[Token(Token = "0x6002337")]
		[Address(RVA = "0x1BCD3F0", Offset = "0x1BC93F0", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE0B80]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnIncomingPacketQueueFullCallbackInternal result = (OnIncomingPacketQueueFullCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE0B90]
				object obj5 = 0;
				object obj6 = default;
				OnIncomingPacketQueueFullCallbackInternal onIncomingPacketQueueFullCallbackInternal = new OnIncomingPacketQueueFullCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE0B88]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onIncomingPacketQueueFullCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnIncomingPacketQueueFullCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnIncomingPacketQueueFullCallbackInternal))]
	[Token(Token = "0x6002338")]
	[Address(RVA = "0x1BD08B0", Offset = "0x1BCC8B0", Length = "0xB0")]
	public static void EntryPoint(ref OnIncomingPacketQueueFullInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CE0D30]
		object obj = 0;
		if (Helper.TryGetCallback<OnIncomingPacketQueueFullInfoInternal, System.__Canon, OnIncomingPacketQueueFullInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
