using System;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007E9")]
internal static class OnLinkAccountCallbackInternalImplementation
{
	[Token(Token = "0x4001611")]
	private static OnLinkAccountCallbackInternal s_Delegate;

	[Token(Token = "0x17000827")]
	public static OnLinkAccountCallbackInternal Delegate
	{
		[Token(Token = "0x60020E8")]
		[Address(RVA = "0x1BC5C24", Offset = "0x1BC1C24", Length = "0xB8")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE0700]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnLinkAccountCallbackInternal result = (OnLinkAccountCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE0710]
				object obj5 = 0;
				object obj6 = default;
				OnLinkAccountCallbackInternal onLinkAccountCallbackInternal = new OnLinkAccountCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE0708]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v68 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onLinkAccountCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v73 @ X8_v13+98]
				object obj11 = 0;
				result = (OnLinkAccountCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnLinkAccountCallbackInternal))]
	[Token(Token = "0x60020E9")]
	[Address(RVA = "0x1BC5B70", Offset = "0x1BC1B70", Length = "0xB4")]
	public static void EntryPoint(ref LinkAccountCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CE06F8]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<LinkAccountCallbackInfoInternal, System.__Canon, LinkAccountCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v58 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
