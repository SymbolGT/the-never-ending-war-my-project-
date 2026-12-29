using System;

namespace Epic.OnlineServices.Sanctions;

[Token(Token = "0x20001CC")]
internal static class CreatePlayerSanctionAppealCallbackInternalImplementation
{
	[Token(Token = "0x40005C8")]
	private static CreatePlayerSanctionAppealCallbackInternal s_Delegate;

	[Token(Token = "0x1700019E")]
	public static CreatePlayerSanctionAppealCallbackInternal Delegate
	{
		[Token(Token = "0x6000954")]
		[Address(RVA = "0x1B611F0", Offset = "0x1B5D1F0", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDCB60]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			CreatePlayerSanctionAppealCallbackInternal result = (CreatePlayerSanctionAppealCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDCB70]
				object obj5 = 0;
				object obj6 = default;
				CreatePlayerSanctionAppealCallbackInternal createPlayerSanctionAppealCallbackInternal = new CreatePlayerSanctionAppealCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDCB68]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = createPlayerSanctionAppealCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (CreatePlayerSanctionAppealCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(CreatePlayerSanctionAppealCallbackInternal))]
	[Token(Token = "0x6000955")]
	[Address(RVA = "0x1B6113C", Offset = "0x1B5D13C", Length = "0xB4")]
	public static void EntryPoint(ref CreatePlayerSanctionAppealCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDCB58]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<CreatePlayerSanctionAppealCallbackInfoInternal, System.__Canon, CreatePlayerSanctionAppealCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
