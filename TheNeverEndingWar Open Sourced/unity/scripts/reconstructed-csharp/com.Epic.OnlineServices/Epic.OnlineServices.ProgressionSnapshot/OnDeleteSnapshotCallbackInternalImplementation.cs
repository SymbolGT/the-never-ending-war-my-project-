using System;

namespace Epic.OnlineServices.ProgressionSnapshot;

[Token(Token = "0x200030A")]
internal static class OnDeleteSnapshotCallbackInternalImplementation
{
	[Token(Token = "0x40008E9")]
	private static OnDeleteSnapshotCallbackInternal s_Delegate;

	[Token(Token = "0x17000305")]
	public static OnDeleteSnapshotCallbackInternal Delegate
	{
		[Token(Token = "0x6000E45")]
		[Address(RVA = "0x1B762D4", Offset = "0x1B722D4", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDD858]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnDeleteSnapshotCallbackInternal result = (OnDeleteSnapshotCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDD868]
				object obj5 = 0;
				object obj6 = default;
				OnDeleteSnapshotCallbackInternal onDeleteSnapshotCallbackInternal = new OnDeleteSnapshotCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDD860]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onDeleteSnapshotCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnDeleteSnapshotCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnDeleteSnapshotCallbackInternal))]
	[Token(Token = "0x6000E46")]
	[Address(RVA = "0x1B76220", Offset = "0x1B72220", Length = "0xB4")]
	public static void EntryPoint(ref DeleteSnapshotCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDD850]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<DeleteSnapshotCallbackInfoInternal, System.__Canon, DeleteSnapshotCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
