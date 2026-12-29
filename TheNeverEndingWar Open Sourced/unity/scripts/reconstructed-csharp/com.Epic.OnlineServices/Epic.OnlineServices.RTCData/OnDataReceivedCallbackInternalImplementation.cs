using System;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x20001EF")]
internal static class OnDataReceivedCallbackInternalImplementation
{
	[Token(Token = "0x400062C")]
	private static OnDataReceivedCallbackInternal s_Delegate;

	[Token(Token = "0x170001C6")]
	public static OnDataReceivedCallbackInternal Delegate
	{
		[Token(Token = "0x60009DA")]
		[Address(RVA = "0x1B63280", Offset = "0x1B5F280", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDCCB0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnDataReceivedCallbackInternal result = (OnDataReceivedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDCCC0]
				object obj5 = 0;
				object obj6 = default;
				OnDataReceivedCallbackInternal onDataReceivedCallbackInternal = new OnDataReceivedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDCCB8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onDataReceivedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnDataReceivedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnDataReceivedCallbackInternal))]
	[Token(Token = "0x60009DB")]
	[Address(RVA = "0x1B631CC", Offset = "0x1B5F1CC", Length = "0xB4")]
	public static void EntryPoint(ref DataReceivedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDCCA8]
		object obj = 0;
		if (Helper.TryGetCallback<DataReceivedCallbackInfoInternal, System.__Canon, DataReceivedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
