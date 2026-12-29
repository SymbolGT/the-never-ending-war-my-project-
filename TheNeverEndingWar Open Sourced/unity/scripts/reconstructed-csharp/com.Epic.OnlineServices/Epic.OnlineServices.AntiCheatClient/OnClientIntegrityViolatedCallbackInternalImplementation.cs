using System;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x200076F")]
internal static class OnClientIntegrityViolatedCallbackInternalImplementation
{
	[Token(Token = "0x4001475")]
	private static OnClientIntegrityViolatedCallbackInternal s_Delegate;

	[Token(Token = "0x1700078F")]
	public static OnClientIntegrityViolatedCallbackInternal Delegate
	{
		[Token(Token = "0x6001ED4")]
		[Address(RVA = "0x1BBBB38", Offset = "0x1BB7B38", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE01F8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnClientIntegrityViolatedCallbackInternal result = (OnClientIntegrityViolatedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE0208]
				object obj5 = 0;
				object obj6 = default;
				OnClientIntegrityViolatedCallbackInternal onClientIntegrityViolatedCallbackInternal = new OnClientIntegrityViolatedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE0200]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onClientIntegrityViolatedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnClientIntegrityViolatedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnClientIntegrityViolatedCallbackInternal))]
	[Token(Token = "0x6001ED5")]
	[Address(RVA = "0x1BBDC00", Offset = "0x1BB9C00", Length = "0xB4")]
	public static void EntryPoint(ref OnClientIntegrityViolatedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CE02B8]
		object obj = 0;
		if (Helper.TryGetCallback<OnClientIntegrityViolatedCallbackInfoInternal, System.__Canon, OnClientIntegrityViolatedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
