using System;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000371")]
internal static class OnDuplicateFileCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40009E5")]
	private static OnDuplicateFileCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x1700036B")]
	public static OnDuplicateFileCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6000FBB")]
		[Address(RVA = "0x1B7C42C", Offset = "0x1B7842C", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDDC48]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnDuplicateFileCompleteCallbackInternal result = (OnDuplicateFileCompleteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDDC58]
				object obj5 = 0;
				object obj6 = default;
				OnDuplicateFileCompleteCallbackInternal onDuplicateFileCompleteCallbackInternal = new OnDuplicateFileCompleteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDDC50]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onDuplicateFileCompleteCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnDuplicateFileCompleteCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnDuplicateFileCompleteCallbackInternal))]
	[Token(Token = "0x6000FBC")]
	[Address(RVA = "0x1B7C378", Offset = "0x1B78378", Length = "0xB4")]
	public static void EntryPoint(ref DuplicateFileCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDDC40]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<DuplicateFileCallbackInfoInternal, System.__Canon, DuplicateFileCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
