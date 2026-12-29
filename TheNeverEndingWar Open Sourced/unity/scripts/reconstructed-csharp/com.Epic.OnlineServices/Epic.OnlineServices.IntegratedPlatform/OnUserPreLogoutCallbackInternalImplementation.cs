using System;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x200055D")]
internal static class OnUserPreLogoutCallbackInternalImplementation
{
	[Token(Token = "0x4000E92")]
	private static OnUserPreLogoutCallbackInternal s_Delegate;

	[Token(Token = "0x1700054C")]
	public static OnUserPreLogoutCallbackInternal Delegate
	{
		[Token(Token = "0x60016DB")]
		[Address(RVA = "0x1B9BF60", Offset = "0x1B97F60", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDEF10]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnUserPreLogoutCallbackInternal result = (OnUserPreLogoutCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDEF20]
				object obj5 = 0;
				object obj6 = default;
				OnUserPreLogoutCallbackInternal onUserPreLogoutCallbackInternal = new OnUserPreLogoutCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDEF18]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onUserPreLogoutCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnUserPreLogoutCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnUserPreLogoutCallbackInternal))]
	[Token(Token = "0x60016DC")]
	[Address(RVA = "0x1B9C90C", Offset = "0x1B9890C", Length = "0xB8")]
	public static IntegratedPlatformPreLogoutAction EntryPoint(ref UserPreLogoutCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDEF68]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<UserPreLogoutCallbackInfoInternal, System.__Canon, UserPreLogoutCallbackInfo>(ref data, out var callback, out var _))
		{
			if (callback != null)
			{
				// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
				IntegratedPlatformPreLogoutAction result = default;
				return result;
			}
			NullReferenceException ex = new NullReferenceException();
			return (IntegratedPlatformPreLogoutAction)ex;
		}
		return IntegratedPlatformPreLogoutAction.ProcessLogoutImmediately;
	}
}
