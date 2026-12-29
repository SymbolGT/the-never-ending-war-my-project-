using System;

namespace Epic.OnlineServices.Sanctions;

[Token(Token = "0x20001D5")]
internal static class OnQueryActivePlayerSanctionsCallbackInternalImplementation
{
	[Token(Token = "0x40005D9")]
	private static OnQueryActivePlayerSanctionsCallbackInternal s_Delegate;

	[Token(Token = "0x170001A7")]
	public static OnQueryActivePlayerSanctionsCallbackInternal Delegate
	{
		[Token(Token = "0x6000974")]
		[Address(RVA = "0x1B619A0", Offset = "0x1B5D9A0", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDCBC0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryActivePlayerSanctionsCallbackInternal result = (OnQueryActivePlayerSanctionsCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDCBD0]
				object obj5 = 0;
				object obj6 = default;
				OnQueryActivePlayerSanctionsCallbackInternal onQueryActivePlayerSanctionsCallbackInternal = new OnQueryActivePlayerSanctionsCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDCBC8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryActivePlayerSanctionsCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryActivePlayerSanctionsCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryActivePlayerSanctionsCallbackInternal))]
	[Token(Token = "0x6000975")]
	[Address(RVA = "0x1B618F0", Offset = "0x1B5D8F0", Length = "0xB0")]
	public static void EntryPoint(ref QueryActivePlayerSanctionsCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDCBB8]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<QueryActivePlayerSanctionsCallbackInfoInternal, System.__Canon, QueryActivePlayerSanctionsCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
