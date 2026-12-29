using System;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200024E")]
internal static class OnQueryOutputDevicesInformationCallbackInternalImplementation
{
	[Token(Token = "0x40006EA")]
	private static OnQueryOutputDevicesInformationCallbackInternal s_Delegate;

	[Token(Token = "0x17000223")]
	public static OnQueryOutputDevicesInformationCallbackInternal Delegate
	{
		[Token(Token = "0x6000B2F")]
		[Address(RVA = "0x1B687D8", Offset = "0x1B647D8", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDD020]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnQueryOutputDevicesInformationCallbackInternal result = (OnQueryOutputDevicesInformationCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDD030]
				object obj5 = 0;
				object obj6 = default;
				OnQueryOutputDevicesInformationCallbackInternal onQueryOutputDevicesInformationCallbackInternal = new OnQueryOutputDevicesInformationCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDD028]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onQueryOutputDevicesInformationCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnQueryOutputDevicesInformationCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryOutputDevicesInformationCallbackInternal))]
	[Token(Token = "0x6000B30")]
	[Address(RVA = "0x1B6872C", Offset = "0x1B6472C", Length = "0xAC")]
	public static void EntryPoint(ref OnQueryOutputDevicesInformationCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDD018]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<OnQueryOutputDevicesInformationCallbackInfoInternal, System.__Canon, OnQueryOutputDevicesInformationCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v54 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
