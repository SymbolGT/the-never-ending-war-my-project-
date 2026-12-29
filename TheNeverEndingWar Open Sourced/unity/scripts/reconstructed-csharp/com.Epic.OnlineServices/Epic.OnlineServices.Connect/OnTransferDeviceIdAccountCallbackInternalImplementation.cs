using System;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006D3")]
internal static class OnTransferDeviceIdAccountCallbackInternalImplementation
{
	[Token(Token = "0x4001241")]
	private static OnTransferDeviceIdAccountCallbackInternal s_Delegate;

	[Token(Token = "0x170006E1")]
	public static OnTransferDeviceIdAccountCallbackInternal Delegate
	{
		[Token(Token = "0x6001C8E")]
		[Address(RVA = "0x1BB57AC", Offset = "0x1BB17AC", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDFEB8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnTransferDeviceIdAccountCallbackInternal result = (OnTransferDeviceIdAccountCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDFEC8]
				object obj5 = 0;
				object obj6 = default;
				OnTransferDeviceIdAccountCallbackInternal onTransferDeviceIdAccountCallbackInternal = new OnTransferDeviceIdAccountCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDFEC0]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onTransferDeviceIdAccountCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnTransferDeviceIdAccountCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnTransferDeviceIdAccountCallbackInternal))]
	[Token(Token = "0x6001C8F")]
	[Address(RVA = "0x1BB56F8", Offset = "0x1BB16F8", Length = "0xB4")]
	public static void EntryPoint(ref TransferDeviceIdAccountCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDFEB0]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<TransferDeviceIdAccountCallbackInfoInternal, System.__Canon, TransferDeviceIdAccountCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
