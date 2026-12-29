using System;

namespace Epic.OnlineServices.Stats;

[Token(Token = "0x20000EE")]
internal static class OnIngestStatCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40003DB")]
	private static OnIngestStatCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x170000DE")]
	public static OnIngestStatCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6000650")]
		[Address(RVA = "0x1B53720", Offset = "0x1B4F720", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDC388]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnIngestStatCompleteCallbackInternal result = (OnIngestStatCompleteCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDC398]
				object obj5 = 0;
				object obj6 = default;
				OnIngestStatCompleteCallbackInternal onIngestStatCompleteCallbackInternal = new OnIngestStatCompleteCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDC390]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onIngestStatCompleteCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnIngestStatCompleteCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnIngestStatCompleteCallbackInternal))]
	[Token(Token = "0x6000651")]
	[Address(RVA = "0x1B53670", Offset = "0x1B4F670", Length = "0xB0")]
	public static void EntryPoint(ref IngestStatCompleteCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDC380]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<IngestStatCompleteCallbackInfoInternal, System.__Canon, IngestStatCompleteCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
