using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000141")]
internal static class OnJoinSessionCallbackInternalImplementation
{
	[Token(Token = "0x4000483")]
	private static OnJoinSessionCallbackInternal s_Delegate;

	[Token(Token = "0x17000127")]
	public static OnJoinSessionCallbackInternal Delegate
	{
		[Token(Token = "0x600075D")]
		[Address(RVA = "0x1B57460", Offset = "0x1B53460", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDC5D8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnJoinSessionCallbackInternal result = (OnJoinSessionCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDC5E8]
				object obj5 = 0;
				object obj6 = default;
				OnJoinSessionCallbackInternal onJoinSessionCallbackInternal = new OnJoinSessionCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDC5E0]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onJoinSessionCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnJoinSessionCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnJoinSessionCallbackInternal))]
	[Token(Token = "0x600075E")]
	[Address(RVA = "0x1B573B4", Offset = "0x1B533B4", Length = "0xAC")]
	public static void EntryPoint(ref JoinSessionCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDC5D0]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<JoinSessionCallbackInfoInternal, System.__Canon, JoinSessionCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v54 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
