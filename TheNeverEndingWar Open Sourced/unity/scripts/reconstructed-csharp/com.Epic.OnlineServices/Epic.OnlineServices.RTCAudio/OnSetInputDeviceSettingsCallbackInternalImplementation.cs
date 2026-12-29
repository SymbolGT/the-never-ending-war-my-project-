using System;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000258")]
internal static class OnSetInputDeviceSettingsCallbackInternalImplementation
{
	[Token(Token = "0x40006F6")]
	private static OnSetInputDeviceSettingsCallbackInternal s_Delegate;

	[Token(Token = "0x1700022C")]
	public static OnSetInputDeviceSettingsCallbackInternal Delegate
	{
		[Token(Token = "0x6000B55")]
		[Address(RVA = "0x1B692E8", Offset = "0x1B652E8", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDD090]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnSetInputDeviceSettingsCallbackInternal result = (OnSetInputDeviceSettingsCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDD0A0]
				object obj5 = 0;
				object obj6 = default;
				OnSetInputDeviceSettingsCallbackInternal onSetInputDeviceSettingsCallbackInternal = new OnSetInputDeviceSettingsCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDD098]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onSetInputDeviceSettingsCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnSetInputDeviceSettingsCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnSetInputDeviceSettingsCallbackInternal))]
	[Token(Token = "0x6000B56")]
	[Address(RVA = "0x1B69234", Offset = "0x1B65234", Length = "0xB4")]
	public static void EntryPoint(ref OnSetInputDeviceSettingsCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDD088]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<OnSetInputDeviceSettingsCallbackInfoInternal, System.__Canon, OnSetInputDeviceSettingsCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
