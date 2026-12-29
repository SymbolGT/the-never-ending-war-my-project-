using System;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x2000705")]
internal static class OnMessageToClientCallbackInternalImplementation
{
	[Token(Token = "0x40012B7")]
	private static OnMessageToClientCallbackInternal s_Delegate;

	[Token(Token = "0x17000715")]
	public static OnMessageToClientCallbackInternal Delegate
	{
		[Token(Token = "0x6001D5E")]
		[Address(RVA = "0x1BB7654", Offset = "0x1BB3654", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE0030]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnMessageToClientCallbackInternal result = (OnMessageToClientCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE0040]
				object obj5 = 0;
				object obj6 = default;
				OnMessageToClientCallbackInternal onMessageToClientCallbackInternal = new OnMessageToClientCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE0038]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onMessageToClientCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnMessageToClientCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnMessageToClientCallbackInternal))]
	[Token(Token = "0x6001D5F")]
	[Address(RVA = "0x1BB9D14", Offset = "0x1BB5D14", Length = "0xB0")]
	public static void EntryPoint(ref OnMessageToClientCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CE00C0]
		object obj = 0;
		if (Helper.TryGetCallback<OnMessageToClientCallbackInfoInternal, System.__Canon, OnMessageToClientCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
