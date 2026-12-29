using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004BF")]
internal static class OnRejectInviteCallbackInternalImplementation
{
	[Token(Token = "0x4000D27")]
	private static OnRejectInviteCallbackInternal s_Delegate;

	[Token(Token = "0x170004B1")]
	public static OnRejectInviteCallbackInternal Delegate
	{
		[Token(Token = "0x60014A6")]
		[Address(RVA = "0x1B8B7E0", Offset = "0x1B877E0", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDE630]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnRejectInviteCallbackInternal result = (OnRejectInviteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDE640]
				object obj5 = 0;
				object obj6 = default;
				OnRejectInviteCallbackInternal onRejectInviteCallbackInternal = new OnRejectInviteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDE638]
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
	[Token(Token = "0x60014A7")]
	[Address(RVA = "0x1B93BCC", Offset = "0x1B8FBCC", Length = "0xB4")]
	public static void EntryPoint(ref RejectInviteCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDE9C8]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<RejectInviteCallbackInfoInternal, System.__Canon, RejectInviteCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
