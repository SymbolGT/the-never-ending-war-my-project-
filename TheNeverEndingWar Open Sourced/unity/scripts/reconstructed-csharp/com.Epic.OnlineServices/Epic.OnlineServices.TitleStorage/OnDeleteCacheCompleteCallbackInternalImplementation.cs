using System;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000BF")]
internal static class OnDeleteCacheCompleteCallbackInternalImplementation
{
	[Token(Token = "0x4000366")]
	private static OnDeleteCacheCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x170000AB")]
	public static OnDeleteCacheCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6000591")]
		[Address(RVA = "0x1B5017C", Offset = "0x1B4C17C", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDC148]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnDeleteCacheCompleteCallbackInternal result = (OnDeleteCacheCompleteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDC158]
				object obj5 = 0;
				object obj6 = default;
				OnDeleteCacheCompleteCallbackInternal onDeleteCacheCompleteCallbackInternal = new OnDeleteCacheCompleteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDC150]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onDeleteCacheCompleteCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnDeleteCacheCompleteCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnDeleteCacheCompleteCallbackInternal))]
	[Token(Token = "0x6000592")]
	[Address(RVA = "0x1B500C8", Offset = "0x1B4C0C8", Length = "0xB4")]
	public static void EntryPoint(ref DeleteCacheCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDC140]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<DeleteCacheCallbackInfoInternal, System.__Canon, DeleteCacheCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
