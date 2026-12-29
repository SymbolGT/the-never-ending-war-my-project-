using System;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000386")]
internal static class OnWriteFileDataCallbackInternalImplementation
{
	[Token(Token = "0x40009EC")]
	private static OnWriteFileDataCallbackInternal s_Delegate;

	[Token(Token = "0x17000372")]
	public static OnWriteFileDataCallbackInternal Delegate
	{
		[Token(Token = "0x6001001")]
		[Address(RVA = "0x1B7E4EC", Offset = "0x1B7A4EC", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDDDA0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			OnWriteFileDataCallbackInternal result = (OnWriteFileDataCallbackInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDDDB0]
				object obj5 = 0;
				object obj6 = default;
				OnWriteFileDataCallbackInternal onWriteFileDataCallbackInternal = new OnWriteFileDataCallbackInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDDDA8]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = onWriteFileDataCallbackInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (OnWriteFileDataCallbackInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(OnWriteFileDataCallbackInternal))]
	[Token(Token = "0x6001002")]
	[Address(RVA = "0x1B7E3EC", Offset = "0x1B7A3EC", Length = "0x100")]
	public unsafe static WriteResult EntryPoint(ref WriteFileDataCallbackInfoInternal data, IntPtr outDataBuffer, out uint outDataWritten)
	{
		if (Helper.TryGetStructCallback<WriteFileDataCallbackInfoInternal, System.__Canon, WriteFileDataCallbackInfo>(ref data, out var callback, out var _))
		{
			if (callback != null)
			{
				// not recovered: Indirect call: [v61 @ stack_-38_v2 (System.__Canon)+18] (should have been resolved before IL gen)
				ArraySegment<byte> arraySegment = default;
				Helper.Get(arraySegment, out *(uint*)null);
				Helper.Copy(arraySegment, (IntPtr)0);
				WriteResult result = default;
				return result;
			}
			NullReferenceException ex = new NullReferenceException();
			return (WriteResult)ex;
		}
		outDataWritten.m_value = 0u;
		return (WriteResult)0;
	}
}
