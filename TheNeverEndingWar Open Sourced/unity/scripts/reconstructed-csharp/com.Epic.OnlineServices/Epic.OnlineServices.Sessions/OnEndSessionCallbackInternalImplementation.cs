using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200013B")]
internal static class OnEndSessionCallbackInternalImplementation
{
	[Token(Token = "0x4000481")]
	private static OnEndSessionCallbackInternal s_Delegate;

	[Token(Token = "0x17000125")]
	public static OnEndSessionCallbackInternal Delegate
	{
		[Token(Token = "0x6000749")]
		[Address(RVA = "0x1B56B58", Offset = "0x1B52B58", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDC578]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnEndSessionCallbackInternal result = (OnEndSessionCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDC588]
				object obj5 = 0;
				object obj6 = default;
				OnEndSessionCallbackInternal onEndSessionCallbackInternal = new OnEndSessionCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDC580]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onEndSessionCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnEndSessionCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnEndSessionCallbackInternal))]
	[Token(Token = "0x600074A")]
	[Address(RVA = "0x1B56AAC", Offset = "0x1B52AAC", Length = "0xAC")]
	public static void EntryPoint(ref EndSessionCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDC570]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<EndSessionCallbackInfoInternal, System.__Canon, EndSessionCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v54 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
