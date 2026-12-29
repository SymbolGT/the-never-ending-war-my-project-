using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200014A")]
internal static class OnRegisterPlayersCallbackInternalImplementation
{
	[Token(Token = "0x4000486")]
	private static OnRegisterPlayersCallbackInternal s_Delegate;

	[Token(Token = "0x1700012A")]
	public static OnRegisterPlayersCallbackInternal Delegate
	{
		[Token(Token = "0x600077B")]
		[Address(RVA = "0x1B581F4", Offset = "0x1B541F4", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDC668]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnRegisterPlayersCallbackInternal result = (OnRegisterPlayersCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDC678]
				object obj5 = 0;
				object obj6 = default;
				OnRegisterPlayersCallbackInternal onRegisterPlayersCallbackInternal = new OnRegisterPlayersCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDC670]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onRegisterPlayersCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnRegisterPlayersCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnRegisterPlayersCallbackInternal))]
	[Token(Token = "0x600077C")]
	[Address(RVA = "0x1B58144", Offset = "0x1B54144", Length = "0xB0")]
	public static void EntryPoint(ref RegisterPlayersCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDC660]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<RegisterPlayersCallbackInfoInternal, System.__Canon, RegisterPlayersCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
