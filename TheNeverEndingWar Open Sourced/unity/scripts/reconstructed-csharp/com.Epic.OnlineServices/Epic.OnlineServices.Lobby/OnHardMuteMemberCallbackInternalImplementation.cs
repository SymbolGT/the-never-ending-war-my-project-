using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000489")]
internal static class OnHardMuteMemberCallbackInternalImplementation
{
	[Token(Token = "0x4000D15")]
	private static OnHardMuteMemberCallbackInternal s_Delegate;

	[Token(Token = "0x1700049F")]
	public static OnHardMuteMemberCallbackInternal Delegate
	{
		[Token(Token = "0x60013F2")]
		[Address(RVA = "0x1B8A034", Offset = "0x1B86034", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDE510]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnHardMuteMemberCallbackInternal result = (OnHardMuteMemberCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDE520]
				object obj5 = 0;
				object obj6 = default;
				OnHardMuteMemberCallbackInternal onHardMuteMemberCallbackInternal = new OnHardMuteMemberCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDE518]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onHardMuteMemberCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnHardMuteMemberCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnHardMuteMemberCallbackInternal))]
	[Token(Token = "0x60013F3")]
	[Address(RVA = "0x1B8F704", Offset = "0x1B8B704", Length = "0xB0")]
	public static void EntryPoint(ref HardMuteMemberCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDE818]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<HardMuteMemberCallbackInfoInternal, System.__Canon, HardMuteMemberCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
