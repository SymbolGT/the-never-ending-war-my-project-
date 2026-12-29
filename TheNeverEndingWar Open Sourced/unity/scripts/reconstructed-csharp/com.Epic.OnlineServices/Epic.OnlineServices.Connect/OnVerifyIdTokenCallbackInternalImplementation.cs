using System;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006D9")]
internal static class OnVerifyIdTokenCallbackInternalImplementation
{
	[Token(Token = "0x4001243")]
	private static OnVerifyIdTokenCallbackInternal s_Delegate;

	[Token(Token = "0x170006E3")]
	public static OnVerifyIdTokenCallbackInternal Delegate
	{
		[Token(Token = "0x6001CA2")]
		[Address(RVA = "0x1BB60C0", Offset = "0x1BB20C0", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDFF18]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnVerifyIdTokenCallbackInternal result = (OnVerifyIdTokenCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDFF28]
				object obj5 = 0;
				object obj6 = default;
				OnVerifyIdTokenCallbackInternal onVerifyIdTokenCallbackInternal = new OnVerifyIdTokenCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDFF20]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onVerifyIdTokenCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnVerifyIdTokenCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnVerifyIdTokenCallbackInternal))]
	[Token(Token = "0x6001CA3")]
	[Address(RVA = "0x1BB6008", Offset = "0x1BB2008", Length = "0xB8")]
	public static void EntryPoint(ref VerifyIdTokenCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDFF10]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<VerifyIdTokenCallbackInfoInternal, System.__Canon, VerifyIdTokenCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v59 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
