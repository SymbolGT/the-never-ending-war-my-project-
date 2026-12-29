using System;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000777")]
internal static class OnMessageToServerCallbackInternalImplementation
{
	[Token(Token = "0x400147D")]
	private static OnMessageToServerCallbackInternal s_Delegate;

	[Token(Token = "0x17000795")]
	public static OnMessageToServerCallbackInternal Delegate
	{
		[Token(Token = "0x6001EF2")]
		[Address(RVA = "0x1BBBFB0", Offset = "0x1BB7FB0", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE0238]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnMessageToServerCallbackInternal result = (OnMessageToServerCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE0248]
				object obj5 = 0;
				object obj6 = default;
				OnMessageToServerCallbackInternal onMessageToServerCallbackInternal = new OnMessageToServerCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE0240]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onMessageToServerCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnMessageToServerCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnMessageToServerCallbackInternal))]
	[Token(Token = "0x6001EF3")]
	[Address(RVA = "0x1BBE4AC", Offset = "0x1BBA4AC", Length = "0xB4")]
	public static void EntryPoint(ref OnMessageToServerCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CE02E8]
		object obj = 0;
		if (Helper.TryGetCallback<OnMessageToServerCallbackInfoInternal, System.__Canon, OnMessageToServerCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
