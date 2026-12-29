using System;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006B5")]
internal static class OnAuthExpirationCallbackInternalImplementation
{
	[Token(Token = "0x4001237")]
	private static OnAuthExpirationCallbackInternal s_Delegate;

	[Token(Token = "0x170006D7")]
	public static OnAuthExpirationCallbackInternal Delegate
	{
		[Token(Token = "0x6001C2A")]
		[Address(RVA = "0x1BB2A70", Offset = "0x1BAEA70", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDFCD8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnAuthExpirationCallbackInternal result = (OnAuthExpirationCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDFCE8]
				object obj5 = 0;
				object obj6 = default;
				OnAuthExpirationCallbackInternal onAuthExpirationCallbackInternal = new OnAuthExpirationCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDFCE0]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onAuthExpirationCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnAuthExpirationCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnAuthExpirationCallbackInternal))]
	[Token(Token = "0x6001C2B")]
	[Address(RVA = "0x1BB29C4", Offset = "0x1BAE9C4", Length = "0xAC")]
	public static void EntryPoint(ref AuthExpirationCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDFCD0]
		object obj = 0;
		if (Helper.TryGetCallback<AuthExpirationCallbackInfoInternal, System.__Canon, AuthExpirationCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v54 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
