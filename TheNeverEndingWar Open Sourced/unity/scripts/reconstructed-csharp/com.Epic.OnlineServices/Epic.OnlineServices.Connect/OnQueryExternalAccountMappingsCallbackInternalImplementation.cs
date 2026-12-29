using System;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006CD")]
internal static class OnQueryExternalAccountMappingsCallbackInternalImplementation
{
	[Token(Token = "0x400123F")]
	private static OnQueryExternalAccountMappingsCallbackInternal s_Delegate;

	[Token(Token = "0x170006DF")]
	public static OnQueryExternalAccountMappingsCallbackInternal Delegate
	{
		[Token(Token = "0x6001C7A")]
		[Address(RVA = "0x1BB4E9C", Offset = "0x1BB0E9C", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDFE58]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryExternalAccountMappingsCallbackInternal result = (OnQueryExternalAccountMappingsCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDFE68]
				object obj5 = 0;
				object obj6 = default;
				OnQueryExternalAccountMappingsCallbackInternal onQueryExternalAccountMappingsCallbackInternal = new OnQueryExternalAccountMappingsCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDFE60]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryExternalAccountMappingsCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryExternalAccountMappingsCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryExternalAccountMappingsCallbackInternal))]
	[Token(Token = "0x6001C7B")]
	[Address(RVA = "0x1BB4DE8", Offset = "0x1BB0DE8", Length = "0xB4")]
	public static void EntryPoint(ref QueryExternalAccountMappingsCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDFE50]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<QueryExternalAccountMappingsCallbackInfoInternal, System.__Canon, QueryExternalAccountMappingsCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
