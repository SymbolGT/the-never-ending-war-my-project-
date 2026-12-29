using System;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000383")]
internal static class OnWriteFileCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40009EB")]
	private static OnWriteFileCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x17000371")]
	public static OnWriteFileCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6000FF7")]
		[Address(RVA = "0x1B7DF6C", Offset = "0x1B79F6C", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDDD68]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnWriteFileCompleteCallbackInternal result = (OnWriteFileCompleteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDDD78]
				object obj5 = 0;
				object obj6 = default;
				OnWriteFileCompleteCallbackInternal onWriteFileCompleteCallbackInternal = new OnWriteFileCompleteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDDD70]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onWriteFileCompleteCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnWriteFileCompleteCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnWriteFileCompleteCallbackInternal))]
	[Token(Token = "0x6000FF8")]
	[Address(RVA = "0x1B7DEBC", Offset = "0x1B79EBC", Length = "0xB0")]
	public static void EntryPoint(ref WriteFileCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDDD60]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<WriteFileCallbackInfoInternal, System.__Canon, WriteFileCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
