using System;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000666")]
internal static class OnSendRequestToJoinCallbackInternalImplementation
{
	[Token(Token = "0x400114D")]
	private static OnSendRequestToJoinCallbackInternal s_Delegate;

	[Token(Token = "0x17000671")]
	public static OnSendRequestToJoinCallbackInternal Delegate
	{
		[Token(Token = "0x6001AF0")]
		[Address(RVA = "0x1BAAE44", Offset = "0x1BA6E44", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDF8A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnSendRequestToJoinCallbackInternal result = (OnSendRequestToJoinCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDF8B0]
				object obj5 = 0;
				object obj6 = default;
				OnSendRequestToJoinCallbackInternal onSendRequestToJoinCallbackInternal = new OnSendRequestToJoinCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDF8A8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onSendRequestToJoinCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnSendRequestToJoinCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnSendRequestToJoinCallbackInternal))]
	[Token(Token = "0x6001AF1")]
	[Address(RVA = "0x1BAE398", Offset = "0x1BAA398", Length = "0xB0")]
	public static void EntryPoint(ref SendRequestToJoinCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDFA20]
		object obj = 0;
		if (Helper.TryGetAndRemoveCallback<SendRequestToJoinCallbackInfoInternal, System.__Canon, SendRequestToJoinCallbackInfo>(ref data, out var _, out var _))
		{
			// not recovered: Indirect call: [v55 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
		}
	}
}
