using System;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200025D")]
internal static class OnSetOutputDeviceSettingsCallbackInternalImplementation
{
	[Token(Token = "0x40006FD")]
	private static OnSetOutputDeviceSettingsCallbackInternal s_Delegate;

	[Token(Token = "0x17000231")]
	public static OnSetOutputDeviceSettingsCallbackInternal Delegate
	{
		[Token(Token = "0x6000B69")]
		[Address(RVA = "0x1B69890", Offset = "0x1B65890", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDD0D0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnSetOutputDeviceSettingsCallbackInternal result = (OnSetOutputDeviceSettingsCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDD0E0]
				object obj5 = 0;
				object obj6 = default;
				OnSetOutputDeviceSettingsCallbackInternal onSetOutputDeviceSettingsCallbackInternal = new OnSetOutputDeviceSettingsCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDD0D8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onSetOutputDeviceSettingsCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnSetOutputDeviceSettingsCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnSetOutputDeviceSettingsCallbackInternal))]
	[Token(Token = "0x6000B6A")]
	[Address(RVA = "0x1B697DC", Offset = "0x1B657DC", Length = "0xB4")]
	public static void EntryPoint(ref OnSetOutputDeviceSettingsCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDD0C8]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<OnSetOutputDeviceSettingsCallbackInfoInternal, System.__Canon, OnSetOutputDeviceSettingsCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
