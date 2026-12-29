using System;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000CE")]
internal static class OnReadFileDataCallbackInternalImplementation
{
	[Token(Token = "0x400036B")]
	private static OnReadFileDataCallbackInternal s_Delegate;

	[Token(Token = "0x170000B0")]
	public static OnReadFileDataCallbackInternal Delegate
	{
		[Token(Token = "0x60005C3")]
		[Address(RVA = "0x1B51838", Offset = "0x1B4D838", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDC238]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnReadFileDataCallbackInternal result = (OnReadFileDataCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDC248]
				object obj5 = 0;
				object obj6 = default;
				OnReadFileDataCallbackInternal onReadFileDataCallbackInternal = new OnReadFileDataCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDC240]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onReadFileDataCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnReadFileDataCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnReadFileDataCallbackInternal))]
	[Token(Token = "0x60005C4")]
	[Address(RVA = "0x1B5177C", Offset = "0x1B4D77C", Length = "0xBC")]
	public static ReadResult EntryPoint(ref ReadFileDataCallbackInfoInternal data)
	{
		// not recovered: Unmanaged memory load: [3CDC230]
		object obj = 0;
		if (Helper.TryGetStructCallback<ReadFileDataCallbackInfoInternal, System.__Canon, ReadFileDataCallbackInfo>(ref data, out var callback, out var _))
		{
			if (callback != null)
			{
				// not recovered: Indirect call: [v56 @ stack_-28_v2 (System.__Canon)+18] (should have been resolved before IL gen)
				ReadResult result = default;
				return result;
			}
			NullReferenceException ex = new NullReferenceException();
			return (ReadResult)ex;
		}
		return (ReadResult)0;
	}
}
