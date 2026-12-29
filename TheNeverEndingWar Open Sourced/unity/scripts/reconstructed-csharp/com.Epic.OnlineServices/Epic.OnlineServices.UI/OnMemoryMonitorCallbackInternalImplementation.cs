using System;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x200007C")]
internal static class OnMemoryMonitorCallbackInternalImplementation
{
	[Token(Token = "0x40002AB")]
	private static OnMemoryMonitorCallbackInternal s_Delegate;

	[Token(Token = "0x1700005F")]
	public static OnMemoryMonitorCallbackInternal Delegate
	{
		[Token(Token = "0x600047F")]
		[Address(RVA = "0x1B4BB54", Offset = "0x1B47B54", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDBEF0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnMemoryMonitorCallbackInternal result = (OnMemoryMonitorCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDBF00]
				object obj5 = 0;
				object obj6 = default;
				OnMemoryMonitorCallbackInternal onMemoryMonitorCallbackInternal = new OnMemoryMonitorCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDBEF8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onMemoryMonitorCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnMemoryMonitorCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnMemoryMonitorCallbackInternal))]
	[Token(Token = "0x6000480")]
	[Address(RVA = "0x1B4BAA8", Offset = "0x1B47AA8", Length = "0xAC")]
	public static void EntryPoint(ref MemoryMonitorCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDBEE8]
		object obj = 0;
		if (Helper.TryGetCallback<MemoryMonitorCallbackInfoInternal, System.__Canon, MemoryMonitorCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v54 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
