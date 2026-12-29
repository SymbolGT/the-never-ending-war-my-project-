using System;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002B0")]
internal static class OnKickCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40007F7")]
	private static OnKickCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x17000297")]
	public static OnKickCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6000CCC")]
		[Address(RVA = "0x1B6FE1C", Offset = "0x1B6BE1C", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDD460]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnKickCompleteCallbackInternal result = (OnKickCompleteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDD470]
				object obj5 = 0;
				object obj6 = default;
				OnKickCompleteCallbackInternal onKickCompleteCallbackInternal = new OnKickCompleteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDD468]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onKickCompleteCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnKickCompleteCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnKickCompleteCallbackInternal))]
	[Token(Token = "0x6000CCD")]
	[Address(RVA = "0x1B6FD70", Offset = "0x1B6BD70", Length = "0xAC")]
	public static void EntryPoint(ref KickCompleteCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDD458]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<KickCompleteCallbackInfoInternal, System.__Canon, KickCompleteCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v54 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
