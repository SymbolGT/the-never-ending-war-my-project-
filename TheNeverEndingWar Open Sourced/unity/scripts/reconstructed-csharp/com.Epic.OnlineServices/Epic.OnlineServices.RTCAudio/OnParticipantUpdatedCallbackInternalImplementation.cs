using System;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000246")]
internal static class OnParticipantUpdatedCallbackInternalImplementation
{
	[Token(Token = "0x40006E4")]
	private static OnParticipantUpdatedCallbackInternal s_Delegate;

	[Token(Token = "0x1700021E")]
	public static OnParticipantUpdatedCallbackInternal Delegate
	{
		[Token(Token = "0x6000B13")]
		[Address(RVA = "0x1B67DF8", Offset = "0x1B63DF8", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDCFC0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnParticipantUpdatedCallbackInternal result = (OnParticipantUpdatedCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDCFD0]
				object obj5 = 0;
				object obj6 = default;
				OnParticipantUpdatedCallbackInternal onParticipantUpdatedCallbackInternal = new OnParticipantUpdatedCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDCFC8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onParticipantUpdatedCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnParticipantUpdatedCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnParticipantUpdatedCallbackInternal))]
	[Token(Token = "0x6000B14")]
	[Address(RVA = "0x1B67D48", Offset = "0x1B63D48", Length = "0xB0")]
	public static void EntryPoint(ref ParticipantUpdatedCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDCFB8]
		object obj = 0;
		if (Helper.TryGetCallback<ParticipantUpdatedCallbackInfoInternal, System.__Canon, ParticipantUpdatedCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
