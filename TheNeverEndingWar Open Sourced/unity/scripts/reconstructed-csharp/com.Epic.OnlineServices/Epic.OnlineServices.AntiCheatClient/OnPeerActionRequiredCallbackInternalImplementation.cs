using System;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x200077C")]
internal static class OnPeerActionRequiredCallbackInternalImplementation
{
	[Token(Token = "0x4001483")]
	private static OnPeerActionRequiredCallbackInternal s_Delegate;

	[Token(Token = "0x17000799")]
	public static OnPeerActionRequiredCallbackInternal Delegate
	{
		[Token(Token = "0x6001F04")]
		[Address(RVA = "0x1BBC1EC", Offset = "0x1BB81EC", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE0258]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnPeerActionRequiredCallbackInternal result = (OnPeerActionRequiredCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE0268]
				object obj5 = 0;
				object obj6 = default;
				OnPeerActionRequiredCallbackInternal onPeerActionRequiredCallbackInternal = new OnPeerActionRequiredCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE0260]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onPeerActionRequiredCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnPeerActionRequiredCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnPeerActionRequiredCallbackInternal))]
	[Token(Token = "0x6001F05")]
	[Address(RVA = "0x1BBE980", Offset = "0x1BBA980", Length = "0xB0")]
	public static void EntryPoint(ref OnClientActionRequiredCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CE0300]
		object obj = 0;
		if (Helper.TryGetCallback<OnClientActionRequiredCallbackInfoInternal, System.__Canon, OnClientActionRequiredCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
