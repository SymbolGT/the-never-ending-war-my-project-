using System;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000640")]
internal static class OnCustomInviteAcceptedCallbackInternalImplementation
{
	[Token(Token = "0x4001123")]
	private static OnCustomInviteAcceptedCallbackInternal s_Delegate;

	[Token(Token = "0x17000653")]
	public static OnCustomInviteAcceptedCallbackInternal Delegate
	{
		[Token(Token = "0x6001A5C")]
		[Address(RVA = "0x1BA90BC", Offset = "0x1BA50BC", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDF760]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnCustomInviteAcceptedCallbackInternal result = (OnCustomInviteAcceptedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDF770]
				object obj5 = 0;
				object obj6 = default;
				OnCustomInviteAcceptedCallbackInternal onCustomInviteAcceptedCallbackInternal = new OnCustomInviteAcceptedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDF768]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onCustomInviteAcceptedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnCustomInviteAcceptedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnCustomInviteAcceptedCallbackInternal))]
	[Token(Token = "0x6001A5D")]
	[Address(RVA = "0x1BAB7C8", Offset = "0x1BA77C8", Length = "0xB0")]
	public static void EntryPoint(ref OnCustomInviteAcceptedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDF8F0]
		object obj = 0;
		if (Helper.TryGetCallback<OnCustomInviteAcceptedCallbackInfoInternal, System.__Canon, OnCustomInviteAcceptedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
