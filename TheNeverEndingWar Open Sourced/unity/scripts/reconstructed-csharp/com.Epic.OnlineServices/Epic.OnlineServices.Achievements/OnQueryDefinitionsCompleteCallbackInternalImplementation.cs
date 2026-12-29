using System;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000837")]
internal static class OnQueryDefinitionsCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40016ED")]
	private static OnQueryDefinitionsCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x17000886")]
	public static OnQueryDefinitionsCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6002231")]
		[Address(RVA = "0x1BC99E8", Offset = "0x1BC59E8", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE0920]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryDefinitionsCompleteCallbackInternal result = (OnQueryDefinitionsCompleteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE0930]
				object obj5 = 0;
				object obj6 = default;
				OnQueryDefinitionsCompleteCallbackInternal onQueryDefinitionsCompleteCallbackInternal = new OnQueryDefinitionsCompleteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE0928]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryDefinitionsCompleteCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryDefinitionsCompleteCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryDefinitionsCompleteCallbackInternal))]
	[Token(Token = "0x6002232")]
	[Address(RVA = "0x1BCB770", Offset = "0x1BC7770", Length = "0xAC")]
	public static void EntryPoint(ref OnQueryDefinitionsCompleteCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CE0A88]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<OnQueryDefinitionsCompleteCallbackInfoInternal, System.__Canon, OnQueryDefinitionsCompleteCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v54 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
