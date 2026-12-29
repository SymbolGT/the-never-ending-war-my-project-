using System;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000774")]
internal static class OnMessageToPeerCallbackInternalImplementation
{
	[Token(Token = "0x400147C")]
	private static OnMessageToPeerCallbackInternal s_Delegate;

	[Token(Token = "0x17000794")]
	public static OnMessageToPeerCallbackInternal Delegate
	{
		[Token(Token = "0x6001EE8")]
		[Address(RVA = "0x1BBBD74", Offset = "0x1BB7D74", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE0218]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnMessageToPeerCallbackInternal result = (OnMessageToPeerCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE0228]
				object obj5 = 0;
				object obj6 = default;
				OnMessageToPeerCallbackInternal onMessageToPeerCallbackInternal = new OnMessageToPeerCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE0220]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onMessageToPeerCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnMessageToPeerCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnMessageToPeerCallbackInternal))]
	[Token(Token = "0x6001EE9")]
	[Address(RVA = "0x1BBE0DC", Offset = "0x1BBA0DC", Length = "0xB0")]
	public static void EntryPoint(ref OnMessageToClientCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CE02D0]
		object obj = 0;
		if (Helper.TryGetCallback<OnMessageToClientCallbackInfoInternal, System.__Canon, OnMessageToClientCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
