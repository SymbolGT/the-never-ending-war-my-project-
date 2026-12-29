using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000138")]
internal static class OnDestroySessionCallbackInternalImplementation
{
	[Token(Token = "0x4000480")]
	private static OnDestroySessionCallbackInternal s_Delegate;

	[Token(Token = "0x17000124")]
	public static OnDestroySessionCallbackInternal Delegate
	{
		[Token(Token = "0x600073F")]
		[Address(RVA = "0x1B566D8", Offset = "0x1B526D8", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDC548]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnDestroySessionCallbackInternal result = (OnDestroySessionCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDC558]
				object obj5 = 0;
				object obj6 = default;
				OnDestroySessionCallbackInternal onDestroySessionCallbackInternal = new OnDestroySessionCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDC550]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onDestroySessionCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnDestroySessionCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnDestroySessionCallbackInternal))]
	[Token(Token = "0x6000740")]
	[Address(RVA = "0x1B5662C", Offset = "0x1B5262C", Length = "0xAC")]
	public static void EntryPoint(ref DestroySessionCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDC540]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<DestroySessionCallbackInfoInternal, System.__Canon, DestroySessionCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v54 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
