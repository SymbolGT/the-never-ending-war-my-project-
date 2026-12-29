using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000498")]
internal static class OnKickMemberCallbackInternalImplementation
{
	[Token(Token = "0x4000D1A")]
	private static OnKickMemberCallbackInternal s_Delegate;

	[Token(Token = "0x170004A4")]
	public static OnKickMemberCallbackInternal Delegate
	{
		[Token(Token = "0x6001424")]
		[Address(RVA = "0x1B8A9D0", Offset = "0x1B869D0", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDE590]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnKickMemberCallbackInternal result = (OnKickMemberCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDE5A0]
				object obj5 = 0;
				object obj6 = default;
				OnKickMemberCallbackInternal onKickMemberCallbackInternal = new OnKickMemberCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDE598]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onKickMemberCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnKickMemberCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnKickMemberCallbackInternal))]
	[Token(Token = "0x6001425")]
	[Address(RVA = "0x1B90A24", Offset = "0x1B8CA24", Length = "0xB4")]
	public static void EntryPoint(ref KickMemberCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDE890]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<KickMemberCallbackInfoInternal, System.__Canon, KickMemberCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
