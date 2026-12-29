using System;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002DB")]
internal static class OnBlockParticipantCallbackInternalImplementation
{
	[Token(Token = "0x4000885")]
	private static OnBlockParticipantCallbackInternal s_Delegate;

	[Token(Token = "0x170002D9")]
	public static OnBlockParticipantCallbackInternal Delegate
	{
		[Token(Token = "0x6000D8E")]
		[Address(RVA = "0x1B726C8", Offset = "0x1B6E6C8", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDD608]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnBlockParticipantCallbackInternal result = (OnBlockParticipantCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDD618]
				object obj5 = 0;
				object obj6 = default;
				OnBlockParticipantCallbackInternal onBlockParticipantCallbackInternal = new OnBlockParticipantCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDD610]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onBlockParticipantCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnBlockParticipantCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnBlockParticipantCallbackInternal))]
	[Token(Token = "0x6000D8F")]
	[Address(RVA = "0x1B72614", Offset = "0x1B6E614", Length = "0xB4")]
	public static void EntryPoint(ref BlockParticipantCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDD600]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<BlockParticipantCallbackInfoInternal, System.__Canon, BlockParticipantCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
