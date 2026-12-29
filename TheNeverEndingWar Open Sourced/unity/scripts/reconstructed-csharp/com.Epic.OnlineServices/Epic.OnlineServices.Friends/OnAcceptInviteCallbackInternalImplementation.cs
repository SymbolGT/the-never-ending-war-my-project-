using System;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x200057E")]
internal static class OnAcceptInviteCallbackInternalImplementation
{
	[Token(Token = "0x4000EEE")]
	private static OnAcceptInviteCallbackInternal s_Delegate;

	[Token(Token = "0x17000570")]
	public static OnAcceptInviteCallbackInternal Delegate
	{
		[Token(Token = "0x6001756")]
		[Address(RVA = "0x1B9D338", Offset = "0x1B99338", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDEFD8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnAcceptInviteCallbackInternal result = (OnAcceptInviteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDEFE8]
				object obj5 = 0;
				object obj6 = default;
				OnAcceptInviteCallbackInternal onAcceptInviteCallbackInternal = new OnAcceptInviteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDEFE0]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onAcceptInviteCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnAcceptInviteCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnAcceptInviteCallbackInternal))]
	[Token(Token = "0x6001757")]
	[Address(RVA = "0x1B9ECD8", Offset = "0x1B9ACD8", Length = "0xB0")]
	public static void EntryPoint(ref AcceptInviteCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDF100]
		object obj = 0;
		// not recovered: Method not found @1EB6090
		object obj3 = default;
		object obj2 = obj3 & 1;
		if (obj2 != null)
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2+18] (should have been resolved before IL gen)
		}
	}
}
