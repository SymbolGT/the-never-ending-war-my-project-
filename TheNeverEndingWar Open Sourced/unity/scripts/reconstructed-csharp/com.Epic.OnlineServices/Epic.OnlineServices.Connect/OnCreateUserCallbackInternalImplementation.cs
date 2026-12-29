using System;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006BB")]
internal static class OnCreateUserCallbackInternalImplementation
{
	[Token(Token = "0x4001239")]
	private static OnCreateUserCallbackInternal s_Delegate;

	[Token(Token = "0x170006D9")]
	public static OnCreateUserCallbackInternal Delegate
	{
		[Token(Token = "0x6001C3E")]
		[Address(RVA = "0x1BB3378", Offset = "0x1BAF378", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDFD38]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnCreateUserCallbackInternal result = (OnCreateUserCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDFD48]
				object obj5 = 0;
				object obj6 = default;
				OnCreateUserCallbackInternal onCreateUserCallbackInternal = new OnCreateUserCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDFD40]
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
	[Token(Token = "0x6001C3F")]
	[Address(RVA = "0x1BB32C4", Offset = "0x1BAF2C4", Length = "0xB4")]
	public static void EntryPoint(ref CreateUserCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDFD30]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<CreateUserCallbackInfoInternal, System.__Canon, CreateUserCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
