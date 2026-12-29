using System;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006BE")]
internal static class OnDeleteDeviceIdCallbackInternalImplementation
{
	[Token(Token = "0x400123A")]
	private static OnDeleteDeviceIdCallbackInternal s_Delegate;

	[Token(Token = "0x170006DA")]
	public static OnDeleteDeviceIdCallbackInternal Delegate
	{
		[Token(Token = "0x6001C48")]
		[Address(RVA = "0x1BB37F8", Offset = "0x1BAF7F8", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDFD68]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnDeleteDeviceIdCallbackInternal result = (OnDeleteDeviceIdCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDFD78]
				object obj5 = 0;
				object obj6 = default;
				OnDeleteDeviceIdCallbackInternal onDeleteDeviceIdCallbackInternal = new OnDeleteDeviceIdCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDFD70]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onDeleteDeviceIdCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnDeleteDeviceIdCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnDeleteDeviceIdCallbackInternal))]
	[Token(Token = "0x6001C49")]
	[Address(RVA = "0x1BB374C", Offset = "0x1BAF74C", Length = "0xAC")]
	public static void EntryPoint(ref DeleteDeviceIdCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDFD60]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<DeleteDeviceIdCallbackInfoInternal, System.__Canon, DeleteDeviceIdCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v54 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
