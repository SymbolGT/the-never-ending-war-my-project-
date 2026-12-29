using System;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200036B")]
internal static class OnDeleteCacheCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40009E3")]
	private static OnDeleteCacheCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x17000369")]
	public static OnDeleteCacheCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6000FA7")]
		[Address(RVA = "0x1B7BB1C", Offset = "0x1B77B1C", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDDBE8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnDeleteCacheCompleteCallbackInternal result = (OnDeleteCacheCompleteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDDBF8]
				object obj5 = 0;
				object obj6 = default;
				OnDeleteCacheCompleteCallbackInternal onDeleteCacheCompleteCallbackInternal = new OnDeleteCacheCompleteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDDBF0]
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
	[Token(Token = "0x6000FA8")]
	[Address(RVA = "0x1B7BA68", Offset = "0x1B77A68", Length = "0xB4")]
	public static void EntryPoint(ref DeleteCacheCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDDBE0]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<DeleteCacheCallbackInfoInternal, System.__Canon, DeleteCacheCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
