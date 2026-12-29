using System;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000374")]
internal static class OnFileTransferProgressCallbackInternalImplementation
{
	[Token(Token = "0x40009E6")]
	private static OnFileTransferProgressCallbackInternal s_Delegate;

	[Token(Token = "0x1700036C")]
	public static OnFileTransferProgressCallbackInternal Delegate
	{
		[Token(Token = "0x6000FC5")]
		[Address(RVA = "0x1B7C8B0", Offset = "0x1B788B0", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDDC78]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnFileTransferProgressCallbackInternal result = (OnFileTransferProgressCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDDC88]
				object obj5 = 0;
				object obj6 = default;
				OnFileTransferProgressCallbackInternal onFileTransferProgressCallbackInternal = new OnFileTransferProgressCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDDC80]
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
	[Token(Token = "0x6000FC6")]
	[Address(RVA = "0x1B7C800", Offset = "0x1B78800", Length = "0xB0")]
	public static void EntryPoint(ref FileTransferProgressCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDDC70]
		object obj = 0;
		// not recovered: Method not found @1ED98B8
		object obj3 = default;
		object obj2 = obj3 & 1;
		if (obj2 != null)
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2+18] (should have been resolved before IL gen)
		}
	}
}
