using System;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000529")]
internal static class OnPermissionsUpdateReceivedCallbackInternalImplementation
{
	[Token(Token = "0x4000E29")]
	private static OnPermissionsUpdateReceivedCallbackInternal s_Delegate;

	[Token(Token = "0x1700051F")]
	public static OnPermissionsUpdateReceivedCallbackInternal Delegate
	{
		[Token(Token = "0x6001627")]
		[Address(RVA = "0x1B98618", Offset = "0x1B94618", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDECE8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnPermissionsUpdateReceivedCallbackInternal result = (OnPermissionsUpdateReceivedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDECF8]
				object obj5 = 0;
				object obj6 = default;
				OnPermissionsUpdateReceivedCallbackInternal onPermissionsUpdateReceivedCallbackInternal = new OnPermissionsUpdateReceivedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDECF0]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onPermissionsUpdateReceivedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnPermissionsUpdateReceivedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnPermissionsUpdateReceivedCallbackInternal))]
	[Token(Token = "0x6001628")]
	[Address(RVA = "0x1B99964", Offset = "0x1B95964", Length = "0xB4")]
	public static void EntryPoint(ref PermissionsUpdateReceivedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDED88]
		object obj = 0;
		if (Helper.TryGetCallback<PermissionsUpdateReceivedCallbackInfoInternal, System.__Canon, PermissionsUpdateReceivedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
