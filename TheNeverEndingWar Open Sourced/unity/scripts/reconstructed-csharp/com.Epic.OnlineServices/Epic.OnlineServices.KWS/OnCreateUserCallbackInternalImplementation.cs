using System;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000526")]
internal static class OnCreateUserCallbackInternalImplementation
{
	[Token(Token = "0x4000E28")]
	private static OnCreateUserCallbackInternal s_Delegate;

	[Token(Token = "0x1700051E")]
	public static OnCreateUserCallbackInternal Delegate
	{
		[Token(Token = "0x600161D")]
		[Address(RVA = "0x1B98934", Offset = "0x1B94934", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDED10]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnCreateUserCallbackInternal result = (OnCreateUserCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDED20]
				object obj5 = 0;
				object obj6 = default;
				OnCreateUserCallbackInternal onCreateUserCallbackInternal = new OnCreateUserCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDED18]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onCreateUserCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnCreateUserCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnCreateUserCallbackInternal))]
	[Token(Token = "0x600161E")]
	[Address(RVA = "0x1B99594", Offset = "0x1B95594", Length = "0xB0")]
	public static void EntryPoint(ref CreateUserCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDED70]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<CreateUserCallbackInfoInternal, System.__Canon, CreateUserCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
