using System;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x200077F")]
internal static class OnPeerAuthStatusChangedCallbackInternalImplementation
{
	[Token(Token = "0x4001484")]
	private static OnPeerAuthStatusChangedCallbackInternal s_Delegate;

	[Token(Token = "0x1700079A")]
	public static OnPeerAuthStatusChangedCallbackInternal Delegate
	{
		[Token(Token = "0x6001F0E")]
		[Address(RVA = "0x1BBC428", Offset = "0x1BB8428", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE0278]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnPeerAuthStatusChangedCallbackInternal result = (OnPeerAuthStatusChangedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE0288]
				object obj5 = 0;
				object obj6 = default;
				OnPeerAuthStatusChangedCallbackInternal onPeerAuthStatusChangedCallbackInternal = new OnPeerAuthStatusChangedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE0280]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onPeerAuthStatusChangedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnPeerAuthStatusChangedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnPeerAuthStatusChangedCallbackInternal))]
	[Token(Token = "0x6001F0F")]
	[Address(RVA = "0x1BBED50", Offset = "0x1BBAD50", Length = "0xB4")]
	public static void EntryPoint(ref OnClientAuthStatusChangedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CE0308]
		object obj = 0;
		if (Helper.TryGetCallback<OnClientAuthStatusChangedCallbackInfoInternal, System.__Canon, OnClientAuthStatusChangedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
