using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000147")]
internal static class OnQueryInvitesCallbackInternalImplementation
{
	[Token(Token = "0x4000485")]
	private static OnQueryInvitesCallbackInternal s_Delegate;

	[Token(Token = "0x17000129")]
	public static OnQueryInvitesCallbackInternal Delegate
	{
		[Token(Token = "0x6000771")]
		[Address(RVA = "0x1B57D70", Offset = "0x1B53D70", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDC638]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryInvitesCallbackInternal result = (OnQueryInvitesCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDC648]
				object obj5 = 0;
				object obj6 = default;
				OnQueryInvitesCallbackInternal onQueryInvitesCallbackInternal = new OnQueryInvitesCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDC640]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryInvitesCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryInvitesCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryInvitesCallbackInternal))]
	[Token(Token = "0x6000772")]
	[Address(RVA = "0x1B57CBC", Offset = "0x1B53CBC", Length = "0xB4")]
	public static void EntryPoint(ref QueryInvitesCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDC630]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<QueryInvitesCallbackInfoInternal, System.__Canon, QueryInvitesCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
