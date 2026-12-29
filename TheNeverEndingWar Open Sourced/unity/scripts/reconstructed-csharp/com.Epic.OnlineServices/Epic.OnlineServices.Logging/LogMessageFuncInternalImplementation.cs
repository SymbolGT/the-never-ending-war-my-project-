using System;

namespace Epic.OnlineServices.Logging;

[Token(Token = "0x20003D4")]
internal static class LogMessageFuncInternalImplementation
{
	[Token(Token = "0x4000B0D")]
	private static LogMessageFuncInternal s_Delegate;

	[Token(Token = "0x170003D8")]
	public static LogMessageFuncInternal Delegate
	{
		[Token(Token = "0x6001149")]
		[Address(RVA = "0x1B83CC8", Offset = "0x1B7FCC8", Length = "0xB4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDE0D8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v36 @ X8_v3+98]
			object obj3 = 0;
			LogMessageFuncInternal result = (LogMessageFuncInternal)obj3;
			bool flag = obj3 == null;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CDE0E8]
				object obj5 = 0;
				object obj6 = default;
				LogMessageFuncInternal logMessageFuncInternal = new LogMessageFuncInternal(null, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDE0E0]
				obj6 = 0;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v66 @ X8_v10+98]
				object obj8 = 0;
				obj8 = logMessageFuncInternal;
				object obj9 = obj;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v71 @ X8_v13+98]
				object obj11 = 0;
				result = (LogMessageFuncInternal)obj11;
			}
			return result;
		}
	}

	[MonoPInvokeCallback(typeof(LogMessageFuncInternal))]
	[Token(Token = "0x600114A")]
	[Address(RVA = "0x1B83BF4", Offset = "0x1B7FBF4", Length = "0xD4")]
	public static void EntryPoint(ref LogMessageInternal message)
	{
		// not recovered: Unmanaged memory load: [3CDE0D0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDE0C8]
		object obj2 = 0;
		// not recovered: Method not found @1ED9624
		object obj4 = default;
		object obj3 = obj4 & 1;
		if (obj3 != null)
		{
			Helper.Get<LogMessageInternal, LogMessage>(ref message, out LogMessage _);
			// not recovered: Indirect call: [v59 @ stack_-28_v2+18] (should have been resolved before IL gen)
		}
	}
}
