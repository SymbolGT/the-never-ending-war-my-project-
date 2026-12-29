using System;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006C1")]
internal static class OnLinkAccountCallbackInternalImplementation
{
	[Token(Token = "0x400123B")]
	private static OnLinkAccountCallbackInternal s_Delegate;

	[Token(Token = "0x170006DB")]
	public static OnLinkAccountCallbackInternal Delegate
	{
		[Token(Token = "0x6001C52")]
		[Address(RVA = "0x1BB3C80", Offset = "0x1BAFC80", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDFD98]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnLinkAccountCallbackInternal result = (OnLinkAccountCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDFDA8]
				object obj5 = 0;
				object obj6 = default;
				OnLinkAccountCallbackInternal onLinkAccountCallbackInternal = new OnLinkAccountCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDFDA0]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onLinkAccountCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnLinkAccountCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnLinkAccountCallbackInternal))]
	[Token(Token = "0x6001C53")]
	[Address(RVA = "0x1BB3BCC", Offset = "0x1BAFBCC", Length = "0xB4")]
	public static void EntryPoint(ref LinkAccountCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDFD90]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<LinkAccountCallbackInfoInternal, System.__Canon, LinkAccountCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
