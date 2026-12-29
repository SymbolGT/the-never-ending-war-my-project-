using System;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000663")]
internal static class OnSendCustomNativeInviteRequestedCallbackInternalImplementation
{
	[Token(Token = "0x400114C")]
	private static OnSendCustomNativeInviteRequestedCallbackInternal s_Delegate;

	[Token(Token = "0x17000670")]
	public static OnSendCustomNativeInviteRequestedCallbackInternal Delegate
	{
		[Token(Token = "0x6001AE6")]
		[Address(RVA = "0x1BAA060", Offset = "0x1BA6060", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDF840]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnSendCustomNativeInviteRequestedCallbackInternal result = (OnSendCustomNativeInviteRequestedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDF850]
				object obj5 = 0;
				object obj6 = default;
				OnSendCustomNativeInviteRequestedCallbackInternal onSendCustomNativeInviteRequestedCallbackInternal = new OnSendCustomNativeInviteRequestedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDF848]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onSendCustomNativeInviteRequestedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnSendCustomNativeInviteRequestedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnSendCustomNativeInviteRequestedCallbackInternal))]
	[Token(Token = "0x6001AE7")]
	[Address(RVA = "0x1BADFC4", Offset = "0x1BA9FC4", Length = "0xB4")]
	public static void EntryPoint(ref SendCustomNativeInviteRequestedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDFA08]
		object obj = 0;
		if (Helper.TryGetCallback<SendCustomNativeInviteRequestedCallbackInfoInternal, System.__Canon, SendCustomNativeInviteRequestedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
