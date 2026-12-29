using System;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000C2")]
internal static class OnFileTransferProgressCallbackInternalImplementation
{
	[Token(Token = "0x4000367")]
	private static OnFileTransferProgressCallbackInternal s_Delegate;

	[Token(Token = "0x170000AC")]
	public static OnFileTransferProgressCallbackInternal Delegate
	{
		[Token(Token = "0x600059B")]
		[Address(RVA = "0x1B50600", Offset = "0x1B4C600", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDC178]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnFileTransferProgressCallbackInternal result = (OnFileTransferProgressCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDC188]
				object obj5 = 0;
				object obj6 = default;
				OnFileTransferProgressCallbackInternal onFileTransferProgressCallbackInternal = new OnFileTransferProgressCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDC180]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onFileTransferProgressCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnFileTransferProgressCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnFileTransferProgressCallbackInternal))]
	[Token(Token = "0x600059C")]
	[Address(RVA = "0x1B50550", Offset = "0x1B4C550", Length = "0xB0")]
	public static void EntryPoint(ref FileTransferProgressCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDC170]
		object obj = 0;
		if (Helper.TryGetStructCallback<FileTransferProgressCallbackInfoInternal, System.__Canon, FileTransferProgressCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
