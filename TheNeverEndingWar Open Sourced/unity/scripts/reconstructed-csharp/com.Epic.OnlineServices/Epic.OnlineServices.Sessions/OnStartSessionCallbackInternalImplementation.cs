using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200015F")]
internal static class OnStartSessionCallbackInternalImplementation
{
	[Token(Token = "0x400048D")]
	private static OnStartSessionCallbackInternal s_Delegate;

	[Token(Token = "0x17000131")]
	public static OnStartSessionCallbackInternal Delegate
	{
		[Token(Token = "0x60007C1")]
		[Address(RVA = "0x1B5A188", Offset = "0x1B56188", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDC7B8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnStartSessionCallbackInternal result = (OnStartSessionCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDC7C8]
				object obj5 = 0;
				object obj6 = default;
				OnStartSessionCallbackInternal onStartSessionCallbackInternal = new OnStartSessionCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDC7C0]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onStartSessionCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnStartSessionCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnStartSessionCallbackInternal))]
	[Token(Token = "0x60007C2")]
	[Address(RVA = "0x1B5A0DC", Offset = "0x1B560DC", Length = "0xAC")]
	public static void EntryPoint(ref StartSessionCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDC7B0]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<StartSessionCallbackInfoInternal, System.__Canon, StartSessionCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v54 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
