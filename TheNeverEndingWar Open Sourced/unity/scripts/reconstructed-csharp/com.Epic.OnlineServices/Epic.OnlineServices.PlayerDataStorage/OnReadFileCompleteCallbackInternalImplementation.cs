using System;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200037D")]
internal static class OnReadFileCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40009E9")]
	private static OnReadFileCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x1700036F")]
	public static OnReadFileCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6000FE3")]
		[Address(RVA = "0x1B7D640", Offset = "0x1B79640", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDDD08]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnReadFileCompleteCallbackInternal result = (OnReadFileCompleteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDDD18]
				object obj5 = 0;
				object obj6 = default;
				OnReadFileCompleteCallbackInternal onReadFileCompleteCallbackInternal = new OnReadFileCompleteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDDD10]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onReadFileCompleteCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnReadFileCompleteCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnReadFileCompleteCallbackInternal))]
	[Token(Token = "0x6000FE4")]
	[Address(RVA = "0x1B7D590", Offset = "0x1B79590", Length = "0xB0")]
	public static void EntryPoint(ref ReadFileCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDDD00]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<ReadFileCallbackInfoInternal, System.__Canon, ReadFileCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
