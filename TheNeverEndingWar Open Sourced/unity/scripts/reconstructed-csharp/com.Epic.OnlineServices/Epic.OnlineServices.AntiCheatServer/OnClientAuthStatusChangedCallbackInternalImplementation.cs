using System;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x2000702")]
internal static class OnClientAuthStatusChangedCallbackInternalImplementation
{
	[Token(Token = "0x40012B6")]
	private static OnClientAuthStatusChangedCallbackInternal s_Delegate;

	[Token(Token = "0x17000714")]
	public static OnClientAuthStatusChangedCallbackInternal Delegate
	{
		[Token(Token = "0x6001D54")]
		[Address(RVA = "0x1BB7418", Offset = "0x1BB3418", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE0010]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnClientAuthStatusChangedCallbackInternal result = (OnClientAuthStatusChangedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE0020]
				object obj5 = 0;
				object obj6 = default;
				OnClientAuthStatusChangedCallbackInternal onClientAuthStatusChangedCallbackInternal = new OnClientAuthStatusChangedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE0018]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onClientAuthStatusChangedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnClientAuthStatusChangedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnClientAuthStatusChangedCallbackInternal))]
	[Token(Token = "0x6001D55")]
	[Address(RVA = "0x1BB9940", Offset = "0x1BB5940", Length = "0xB4")]
	public static void EntryPoint(ref OnClientAuthStatusChangedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CE00A8]
		object obj = 0;
		if (Helper.TryGetCallback<OnClientAuthStatusChangedCallbackInfoInternal, System.__Canon, OnClientAuthStatusChangedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
