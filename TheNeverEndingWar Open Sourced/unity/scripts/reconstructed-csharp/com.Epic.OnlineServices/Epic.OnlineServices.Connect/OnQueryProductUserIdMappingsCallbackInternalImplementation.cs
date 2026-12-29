using System;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006D0")]
internal static class OnQueryProductUserIdMappingsCallbackInternalImplementation
{
	[Token(Token = "0x4001240")]
	private static OnQueryProductUserIdMappingsCallbackInternal s_Delegate;

	[Token(Token = "0x170006E0")]
	public static OnQueryProductUserIdMappingsCallbackInternal Delegate
	{
		[Token(Token = "0x6001C84")]
		[Address(RVA = "0x1BB5324", Offset = "0x1BB1324", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDFE88]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryProductUserIdMappingsCallbackInternal result = (OnQueryProductUserIdMappingsCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDFE98]
				object obj5 = 0;
				object obj6 = default;
				OnQueryProductUserIdMappingsCallbackInternal onQueryProductUserIdMappingsCallbackInternal = new OnQueryProductUserIdMappingsCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDFE90]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryProductUserIdMappingsCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryProductUserIdMappingsCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryProductUserIdMappingsCallbackInternal))]
	[Token(Token = "0x6001C85")]
	[Address(RVA = "0x1BB5270", Offset = "0x1BB1270", Length = "0xB4")]
	public static void EntryPoint(ref QueryProductUserIdMappingsCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDFE80]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<QueryProductUserIdMappingsCallbackInfoInternal, System.__Canon, QueryProductUserIdMappingsCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
