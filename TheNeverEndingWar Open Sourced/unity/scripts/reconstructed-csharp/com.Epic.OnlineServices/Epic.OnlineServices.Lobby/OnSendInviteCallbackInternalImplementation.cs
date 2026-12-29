using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004C2")]
internal static class OnSendInviteCallbackInternalImplementation
{
	[Token(Token = "0x4000D28")]
	private static OnSendInviteCallbackInternal s_Delegate;

	[Token(Token = "0x170004B2")]
	public static OnSendInviteCallbackInternal Delegate
	{
		[Token(Token = "0x60014B0")]
		[Address(RVA = "0x1B8BF38", Offset = "0x1B87F38", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDE650]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnSendInviteCallbackInternal result = (OnSendInviteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDE660]
				object obj5 = 0;
				object obj6 = default;
				OnSendInviteCallbackInternal onSendInviteCallbackInternal = new OnSendInviteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDE658]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onSendInviteCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnSendInviteCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnSendInviteCallbackInternal))]
	[Token(Token = "0x60014B1")]
	[Address(RVA = "0x1B93FA0", Offset = "0x1B8FFA0", Length = "0xB4")]
	public static void EntryPoint(ref SendInviteCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDE9E0]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<SendInviteCallbackInfoInternal, System.__Canon, SendInviteCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
