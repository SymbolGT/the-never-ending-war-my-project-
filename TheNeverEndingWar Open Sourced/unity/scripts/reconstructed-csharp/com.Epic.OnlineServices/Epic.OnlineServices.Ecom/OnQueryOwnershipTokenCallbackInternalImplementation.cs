using System;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005F7")]
internal static class OnQueryOwnershipTokenCallbackInternalImplementation
{
	[Token(Token = "0x400106C")]
	private static OnQueryOwnershipTokenCallbackInternal s_Delegate;

	[Token(Token = "0x17000607")]
	public static OnQueryOwnershipTokenCallbackInternal Delegate
	{
		[Token(Token = "0x6001952")]
		[Address(RVA = "0x1BA4D70", Offset = "0x1BA0D70", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDF440]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryOwnershipTokenCallbackInternal result = (OnQueryOwnershipTokenCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDF450]
				object obj5 = 0;
				object obj6 = default;
				OnQueryOwnershipTokenCallbackInternal onQueryOwnershipTokenCallbackInternal = new OnQueryOwnershipTokenCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDF448]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryOwnershipTokenCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryOwnershipTokenCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryOwnershipTokenCallbackInternal))]
	[Token(Token = "0x6001953")]
	[Address(RVA = "0x1BA72C4", Offset = "0x1BA32C4", Length = "0xB0")]
	public static void EntryPoint(ref QueryOwnershipTokenCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDF5E8]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<QueryOwnershipTokenCallbackInfoInternal, System.__Canon, QueryOwnershipTokenCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
