using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200014D")]
internal static class OnRejectInviteCallbackInternalImplementation
{
	[Token(Token = "0x4000487")]
	private static OnRejectInviteCallbackInternal s_Delegate;

	[Token(Token = "0x1700012B")]
	public static OnRejectInviteCallbackInternal Delegate
	{
		[Token(Token = "0x6000785")]
		[Address(RVA = "0x1B58674", Offset = "0x1B54674", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDC698]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnRejectInviteCallbackInternal result = (OnRejectInviteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDC6A8]
				object obj5 = 0;
				object obj6 = default;
				OnRejectInviteCallbackInternal onRejectInviteCallbackInternal = new OnRejectInviteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDC6A0]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onRejectInviteCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnRejectInviteCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnRejectInviteCallbackInternal))]
	[Token(Token = "0x6000786")]
	[Address(RVA = "0x1B585C8", Offset = "0x1B545C8", Length = "0xAC")]
	public static void EntryPoint(ref RejectInviteCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDC690]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<RejectInviteCallbackInfoInternal, System.__Canon, RejectInviteCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v54 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
