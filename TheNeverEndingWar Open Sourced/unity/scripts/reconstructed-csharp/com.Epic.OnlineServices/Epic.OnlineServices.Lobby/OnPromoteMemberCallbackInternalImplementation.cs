using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004B6")]
internal static class OnPromoteMemberCallbackInternalImplementation
{
	[Token(Token = "0x4000D24")]
	private static OnPromoteMemberCallbackInternal s_Delegate;

	[Token(Token = "0x170004AE")]
	public static OnPromoteMemberCallbackInternal Delegate
	{
		[Token(Token = "0x6001488")]
		[Address(RVA = "0x1B8B270", Offset = "0x1B87270", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDE5F0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnPromoteMemberCallbackInternal result = (OnPromoteMemberCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDE600]
				object obj5 = 0;
				object obj6 = default;
				OnPromoteMemberCallbackInternal onPromoteMemberCallbackInternal = new OnPromoteMemberCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDE5F8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onPromoteMemberCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnPromoteMemberCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnPromoteMemberCallbackInternal))]
	[Token(Token = "0x6001489")]
	[Address(RVA = "0x1B93054", Offset = "0x1B8F054", Length = "0xB4")]
	public static void EntryPoint(ref PromoteMemberCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDE980]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<PromoteMemberCallbackInfoInternal, System.__Canon, PromoteMemberCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
