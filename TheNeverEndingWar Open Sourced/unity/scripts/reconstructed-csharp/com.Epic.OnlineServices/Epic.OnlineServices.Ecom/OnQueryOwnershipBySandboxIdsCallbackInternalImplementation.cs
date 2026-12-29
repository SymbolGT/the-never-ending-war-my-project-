using System;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005F1")]
internal static class OnQueryOwnershipBySandboxIdsCallbackInternalImplementation
{
	[Token(Token = "0x400106A")]
	private static OnQueryOwnershipBySandboxIdsCallbackInternal s_Delegate;

	[Token(Token = "0x17000605")]
	public static OnQueryOwnershipBySandboxIdsCallbackInternal Delegate
	{
		[Token(Token = "0x600193E")]
		[Address(RVA = "0x1BA4A94", Offset = "0x1BA0A94", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDF420]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryOwnershipBySandboxIdsCallbackInternal result = (OnQueryOwnershipBySandboxIdsCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDF430]
				object obj5 = 0;
				object obj6 = default;
				OnQueryOwnershipBySandboxIdsCallbackInternal onQueryOwnershipBySandboxIdsCallbackInternal = new OnQueryOwnershipBySandboxIdsCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDF428]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryOwnershipBySandboxIdsCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryOwnershipBySandboxIdsCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryOwnershipBySandboxIdsCallbackInternal))]
	[Token(Token = "0x600193F")]
	[Address(RVA = "0x1BA6B24", Offset = "0x1BA2B24", Length = "0xB0")]
	public static void EntryPoint(ref QueryOwnershipBySandboxIdsCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDF5B8]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<QueryOwnershipBySandboxIdsCallbackInfoInternal, System.__Canon, QueryOwnershipBySandboxIdsCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
