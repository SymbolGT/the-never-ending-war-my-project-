using System;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x200064D")]
internal static class OnRejectRequestToJoinCallbackInternalImplementation
{
	[Token(Token = "0x400113A")]
	private static OnRejectRequestToJoinCallbackInternal s_Delegate;

	[Token(Token = "0x17000662")]
	public static OnRejectRequestToJoinCallbackInternal Delegate
	{
		[Token(Token = "0x6001A96")]
		[Address(RVA = "0x1BAA504", Offset = "0x1BA6504", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDF860]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnRejectRequestToJoinCallbackInternal result = (OnRejectRequestToJoinCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDF870]
				object obj5 = 0;
				object obj6 = default;
				OnRejectRequestToJoinCallbackInternal onRejectRequestToJoinCallbackInternal = new OnRejectRequestToJoinCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDF868]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onRejectRequestToJoinCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnRejectRequestToJoinCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnRejectRequestToJoinCallbackInternal))]
	[Token(Token = "0x6001A97")]
	[Address(RVA = "0x1BAC670", Offset = "0x1BA8670", Length = "0xB0")]
	public static void EntryPoint(ref RejectRequestToJoinCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDF958]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<RejectRequestToJoinCallbackInfoInternal, System.__Canon, RejectRequestToJoinCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
