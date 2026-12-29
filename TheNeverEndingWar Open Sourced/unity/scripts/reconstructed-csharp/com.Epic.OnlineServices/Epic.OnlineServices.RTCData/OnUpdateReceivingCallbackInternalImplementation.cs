using System;

namespace Epic.OnlineServices.RTCData;

[Token(Token = "0x20001F5")]
internal static class OnUpdateReceivingCallbackInternalImplementation
{
	[Token(Token = "0x400062E")]
	private static OnUpdateReceivingCallbackInternal s_Delegate;

	[Token(Token = "0x170001C8")]
	public static OnUpdateReceivingCallbackInternal Delegate
	{
		[Token(Token = "0x60009EE")]
		[Address(RVA = "0x1B63B8C", Offset = "0x1B5FB8C", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDCD10]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnUpdateReceivingCallbackInternal result = (OnUpdateReceivingCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDCD20]
				object obj5 = 0;
				object obj6 = default;
				OnUpdateReceivingCallbackInternal onUpdateReceivingCallbackInternal = new OnUpdateReceivingCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDCD18]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onUpdateReceivingCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnUpdateReceivingCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnUpdateReceivingCallbackInternal))]
	[Token(Token = "0x60009EF")]
	[Address(RVA = "0x1B63AD8", Offset = "0x1B5FAD8", Length = "0xB4")]
	public static void EntryPoint(ref UpdateReceivingCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDCD08]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<UpdateReceivingCallbackInfoInternal, System.__Canon, UpdateReceivingCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
