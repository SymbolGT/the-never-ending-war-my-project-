using System;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000249")]
internal static class OnQueryInputDevicesInformationCallbackInternalImplementation
{
	[Token(Token = "0x40006E5")]
	private static OnQueryInputDevicesInformationCallbackInternal s_Delegate;

	[Token(Token = "0x1700021F")]
	public static OnQueryInputDevicesInformationCallbackInternal Delegate
	{
		[Token(Token = "0x6000B1D")]
		[Address(RVA = "0x1B68278", Offset = "0x1B64278", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDCFF0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryInputDevicesInformationCallbackInternal result = (OnQueryInputDevicesInformationCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDD000]
				object obj5 = 0;
				object obj6 = default;
				OnQueryInputDevicesInformationCallbackInternal onQueryInputDevicesInformationCallbackInternal = new OnQueryInputDevicesInformationCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDCFF8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryInputDevicesInformationCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryInputDevicesInformationCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryInputDevicesInformationCallbackInternal))]
	[Token(Token = "0x6000B1E")]
	[Address(RVA = "0x1B681CC", Offset = "0x1B641CC", Length = "0xAC")]
	public static void EntryPoint(ref OnQueryInputDevicesInformationCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDCFE8]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<OnQueryInputDevicesInformationCallbackInfoInternal, System.__Canon, OnQueryInputDevicesInformationCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v54 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
