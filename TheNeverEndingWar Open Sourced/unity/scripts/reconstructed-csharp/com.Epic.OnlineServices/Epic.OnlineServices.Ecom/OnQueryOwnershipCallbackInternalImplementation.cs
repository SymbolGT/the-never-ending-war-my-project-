using System;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005F4")]
internal static class OnQueryOwnershipCallbackInternalImplementation
{
	[Token(Token = "0x400106B")]
	private static OnQueryOwnershipCallbackInternal s_Delegate;

	[Token(Token = "0x17000606")]
	public static OnQueryOwnershipCallbackInternal Delegate
	{
		[Token(Token = "0x6001948")]
		[Address(RVA = "0x1BA47CC", Offset = "0x1BA07CC", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDF400]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryOwnershipCallbackInternal result = (OnQueryOwnershipCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDF410]
				object obj5 = 0;
				object obj6 = default;
				OnQueryOwnershipCallbackInternal onQueryOwnershipCallbackInternal = new OnQueryOwnershipCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDF408]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryOwnershipCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryOwnershipCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryOwnershipCallbackInternal))]
	[Token(Token = "0x6001949")]
	[Address(RVA = "0x1BA6EF4", Offset = "0x1BA2EF4", Length = "0xB0")]
	public static void EntryPoint(ref QueryOwnershipCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDF5D0]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<QueryOwnershipCallbackInfoInternal, System.__Canon, QueryOwnershipCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
