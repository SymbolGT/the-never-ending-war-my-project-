using System;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000074")]
internal static class OnDisplaySettingsUpdatedCallbackInternalImplementation
{
	[Token(Token = "0x40002A3")]
	private static OnDisplaySettingsUpdatedCallbackInternal s_Delegate;

	[Token(Token = "0x17000059")]
	public static OnDisplaySettingsUpdatedCallbackInternal Delegate
	{
		[Token(Token = "0x6000461")]
		[Address(RVA = "0x1B4B148", Offset = "0x1B47148", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDBE90]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnDisplaySettingsUpdatedCallbackInternal result = (OnDisplaySettingsUpdatedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDBEA0]
				object obj5 = 0;
				object obj6 = default;
				OnDisplaySettingsUpdatedCallbackInternal onDisplaySettingsUpdatedCallbackInternal = new OnDisplaySettingsUpdatedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDBE98]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onDisplaySettingsUpdatedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnDisplaySettingsUpdatedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnDisplaySettingsUpdatedCallbackInternal))]
	[Token(Token = "0x6000462")]
	[Address(RVA = "0x1B4B09C", Offset = "0x1B4709C", Length = "0xAC")]
	public static void EntryPoint(ref OnDisplaySettingsUpdatedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDBE88]
		object obj = 0;
		if (Helper.TryGetCallback<OnDisplaySettingsUpdatedCallbackInfoInternal, System.__Canon, OnDisplaySettingsUpdatedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v54 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
