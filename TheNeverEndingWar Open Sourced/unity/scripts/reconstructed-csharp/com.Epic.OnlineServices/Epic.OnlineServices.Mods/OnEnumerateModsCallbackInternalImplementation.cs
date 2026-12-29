using System;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003B1")]
internal static class OnEnumerateModsCallbackInternalImplementation
{
	[Token(Token = "0x4000A9A")]
	private static OnEnumerateModsCallbackInternal s_Delegate;

	[Token(Token = "0x170003B7")]
	public static OnEnumerateModsCallbackInternal Delegate
	{
		[Token(Token = "0x60010CE")]
		[Address(RVA = "0x1B810B4", Offset = "0x1B7D0B4", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDDF50]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnEnumerateModsCallbackInternal result = (OnEnumerateModsCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDDF60]
				object obj5 = 0;
				object obj6 = default;
				OnEnumerateModsCallbackInternal onEnumerateModsCallbackInternal = new OnEnumerateModsCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDDF58]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onEnumerateModsCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnEnumerateModsCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnEnumerateModsCallbackInternal))]
	[Token(Token = "0x60010CF")]
	[Address(RVA = "0x1B81CAC", Offset = "0x1B7DCAC", Length = "0xB0")]
	public static void EntryPoint(ref EnumerateModsCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDDFD8]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<EnumerateModsCallbackInfoInternal, System.__Canon, EnumerateModsCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
