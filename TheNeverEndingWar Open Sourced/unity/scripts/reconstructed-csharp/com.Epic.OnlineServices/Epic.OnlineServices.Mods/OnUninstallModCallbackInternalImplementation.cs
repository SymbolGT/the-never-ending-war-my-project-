using System;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003B7")]
internal static class OnUninstallModCallbackInternalImplementation
{
	[Token(Token = "0x4000A9C")]
	private static OnUninstallModCallbackInternal s_Delegate;

	[Token(Token = "0x170003B9")]
	public static OnUninstallModCallbackInternal Delegate
	{
		[Token(Token = "0x60010E2")]
		[Address(RVA = "0x1B815E0", Offset = "0x1B7D5E0", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDDF90]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnUninstallModCallbackInternal result = (OnUninstallModCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDDFA0]
				object obj5 = 0;
				object obj6 = default;
				OnUninstallModCallbackInternal onUninstallModCallbackInternal = new OnUninstallModCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDDF98]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onUninstallModCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnUninstallModCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnUninstallModCallbackInternal))]
	[Token(Token = "0x60010E3")]
	[Address(RVA = "0x1B82450", Offset = "0x1B7E450", Length = "0xB4")]
	public static void EntryPoint(ref UninstallModCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDE008]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<UninstallModCallbackInfoInternal, System.__Canon, UninstallModCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v58 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
