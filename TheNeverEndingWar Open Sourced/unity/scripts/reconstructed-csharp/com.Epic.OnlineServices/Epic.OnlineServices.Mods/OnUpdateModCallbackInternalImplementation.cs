using System;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003BA")]
internal static class OnUpdateModCallbackInternalImplementation
{
	[Token(Token = "0x4000A9D")]
	private static OnUpdateModCallbackInternal s_Delegate;

	[Token(Token = "0x170003BA")]
	public static OnUpdateModCallbackInternal Delegate
	{
		[Token(Token = "0x60010EC")]
		[Address(RVA = "0x1B818D8", Offset = "0x1B7D8D8", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDDFB0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnUpdateModCallbackInternal result = (OnUpdateModCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDDFC0]
				object obj5 = 0;
				object obj6 = default;
				OnUpdateModCallbackInternal onUpdateModCallbackInternal = new OnUpdateModCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDDFB8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onUpdateModCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnUpdateModCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnUpdateModCallbackInternal))]
	[Token(Token = "0x60010ED")]
	[Address(RVA = "0x1B82824", Offset = "0x1B7E824", Length = "0xB4")]
	public static void EntryPoint(ref UpdateModCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDE020]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<UpdateModCallbackInfoInternal, System.__Canon, UpdateModCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v58 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
