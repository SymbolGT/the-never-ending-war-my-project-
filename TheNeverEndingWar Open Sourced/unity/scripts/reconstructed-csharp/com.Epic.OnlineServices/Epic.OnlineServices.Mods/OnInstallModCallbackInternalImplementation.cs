using System;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003B4")]
internal static class OnInstallModCallbackInternalImplementation
{
	[Token(Token = "0x4000A9B")]
	private static OnInstallModCallbackInternal s_Delegate;

	[Token(Token = "0x170003B8")]
	public static OnInstallModCallbackInternal Delegate
	{
		[Token(Token = "0x60010D8")]
		[Address(RVA = "0x1B812E8", Offset = "0x1B7D2E8", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDDF70]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnInstallModCallbackInternal result = (OnInstallModCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDDF80]
				object obj5 = 0;
				object obj6 = default;
				OnInstallModCallbackInternal onInstallModCallbackInternal = new OnInstallModCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDDF78]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onInstallModCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnInstallModCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnInstallModCallbackInternal))]
	[Token(Token = "0x60010D9")]
	[Address(RVA = "0x1B8207C", Offset = "0x1B7E07C", Length = "0xB4")]
	public static void EntryPoint(ref InstallModCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDDFF0]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<InstallModCallbackInfoInternal, System.__Canon, InstallModCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v58 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
