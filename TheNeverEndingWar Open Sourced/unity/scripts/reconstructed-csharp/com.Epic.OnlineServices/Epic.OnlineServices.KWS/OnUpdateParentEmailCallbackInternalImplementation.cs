using System;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000535")]
internal static class OnUpdateParentEmailCallbackInternalImplementation
{
	[Token(Token = "0x4000E2D")]
	private static OnUpdateParentEmailCallbackInternal s_Delegate;

	[Token(Token = "0x17000523")]
	public static OnUpdateParentEmailCallbackInternal Delegate
	{
		[Token(Token = "0x600164F")]
		[Address(RVA = "0x1B9AAD0", Offset = "0x1B96AD0", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDEE20]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnUpdateParentEmailCallbackInternal result = (OnUpdateParentEmailCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDEE30]
				object obj5 = 0;
				object obj6 = default;
				OnUpdateParentEmailCallbackInternal onUpdateParentEmailCallbackInternal = new OnUpdateParentEmailCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDEE28]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onUpdateParentEmailCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnUpdateParentEmailCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnUpdateParentEmailCallbackInternal))]
	[Token(Token = "0x6001650")]
	[Address(RVA = "0x1B9AA1C", Offset = "0x1B96A1C", Length = "0xB4")]
	public static void EntryPoint(ref UpdateParentEmailCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDEE18]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<UpdateParentEmailCallbackInfoInternal, System.__Canon, UpdateParentEmailCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
