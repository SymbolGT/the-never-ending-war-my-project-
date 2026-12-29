using System;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x200034F")]
internal static class SetPresenceCompleteCallbackInternalImplementation
{
	[Token(Token = "0x4000994")]
	private static SetPresenceCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x17000344")]
	public static SetPresenceCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6000F3E")]
		[Address(RVA = "0x1B793BC", Offset = "0x1B753BC", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDDA10]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			SetPresenceCompleteCallbackInternal result = (SetPresenceCompleteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDDA20]
				object obj5 = 0;
				object obj6 = default;
				SetPresenceCompleteCallbackInternal setPresenceCompleteCallbackInternal = new SetPresenceCompleteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDDA18]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = setPresenceCompleteCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (SetPresenceCompleteCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(SetPresenceCompleteCallbackInternal))]
	[Token(Token = "0x6000F3F")]
	[Address(RVA = "0x1B7A994", Offset = "0x1B76994", Length = "0xB0")]
	public static void EntryPoint(ref SetPresenceCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDDB08]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<SetPresenceCallbackInfoInternal, System.__Canon, SetPresenceCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
