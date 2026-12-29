using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000153")]
internal static class OnSendSessionNativeInviteRequestedCallbackInternalImplementation
{
	[Token(Token = "0x4000489")]
	private static OnSendSessionNativeInviteRequestedCallbackInternal s_Delegate;

	[Token(Token = "0x1700012D")]
	public static OnSendSessionNativeInviteRequestedCallbackInternal Delegate
	{
		[Token(Token = "0x6000799")]
		[Address(RVA = "0x1B58F7C", Offset = "0x1B54F7C", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDC6F8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnSendSessionNativeInviteRequestedCallbackInternal result = (OnSendSessionNativeInviteRequestedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDC708]
				object obj5 = 0;
				object obj6 = default;
				OnSendSessionNativeInviteRequestedCallbackInternal onSendSessionNativeInviteRequestedCallbackInternal = new OnSendSessionNativeInviteRequestedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDC700]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onSendSessionNativeInviteRequestedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnSendSessionNativeInviteRequestedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnSendSessionNativeInviteRequestedCallbackInternal))]
	[Token(Token = "0x600079A")]
	[Address(RVA = "0x1B58EC8", Offset = "0x1B54EC8", Length = "0xB4")]
	public static void EntryPoint(ref SendSessionNativeInviteRequestedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDC6F0]
		object obj = 0;
		if (Helper.TryGetCallback<SendSessionNativeInviteRequestedCallbackInfoInternal, System.__Canon, SendSessionNativeInviteRequestedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
