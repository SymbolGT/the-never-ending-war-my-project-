using System;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007E6")]
internal static class OnDeletePersistentAuthCallbackInternalImplementation
{
	[Token(Token = "0x4001610")]
	private static OnDeletePersistentAuthCallbackInternal s_Delegate;

	[Token(Token = "0x17000826")]
	public static OnDeletePersistentAuthCallbackInternal Delegate
	{
		[Token(Token = "0x60020DE")]
		[Address(RVA = "0x1BC32EC", Offset = "0x1BBF2EC", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE0598]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnDeletePersistentAuthCallbackInternal result = (OnDeletePersistentAuthCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE05A8]
				object obj5 = 0;
				object obj6 = default;
				OnDeletePersistentAuthCallbackInternal onDeletePersistentAuthCallbackInternal = new OnDeletePersistentAuthCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE05A0]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onDeletePersistentAuthCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnDeletePersistentAuthCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnDeletePersistentAuthCallbackInternal))]
	[Token(Token = "0x60020DF")]
	[Address(RVA = "0x1BC57A4", Offset = "0x1BC17A4", Length = "0xAC")]
	public static void EntryPoint(ref DeletePersistentAuthCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CE06E0]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<DeletePersistentAuthCallbackInfoInternal, System.__Canon, DeletePersistentAuthCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v54 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
