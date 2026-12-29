using System;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000253")]
internal static class OnRegisterPlatformUserCallbackInternalImplementation
{
	[Token(Token = "0x40006EF")]
	private static OnRegisterPlatformUserCallbackInternal s_Delegate;

	[Token(Token = "0x17000227")]
	public static OnRegisterPlatformUserCallbackInternal Delegate
	{
		[Token(Token = "0x6000B41")]
		[Address(RVA = "0x1B68D40", Offset = "0x1B64D40", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDD050]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnRegisterPlatformUserCallbackInternal result = (OnRegisterPlatformUserCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDD060]
				object obj5 = 0;
				object obj6 = default;
				OnRegisterPlatformUserCallbackInternal onRegisterPlatformUserCallbackInternal = new OnRegisterPlatformUserCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDD058]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onRegisterPlatformUserCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnRegisterPlatformUserCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnRegisterPlatformUserCallbackInternal))]
	[Token(Token = "0x6000B42")]
	[Address(RVA = "0x1B68C8C", Offset = "0x1B64C8C", Length = "0xB4")]
	public static void EntryPoint(ref OnRegisterPlatformUserCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDD048]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<OnRegisterPlatformUserCallbackInfoInternal, System.__Canon, OnRegisterPlatformUserCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
