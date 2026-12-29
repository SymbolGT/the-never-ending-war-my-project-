using System;

namespace Epic.OnlineServices.Logging;

[Token(Token = "0x20003D5")]
public sealed class LoggingInterface
{
	[Token(Token = "0x600114B")]
	[Address(RVA = "0x1B83D7C", Offset = "0x1B7FD7C", Length = "0xF0")]
	public static Result SetCallback(LogMessageFunc callback)
	{
		// not recovered: Unmanaged memory load: [3CDBE00]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		Delegate[] array = default;
		object obj2;
		IndexOutOfRangeException ex = default;
		object obj3;
		if (array != null)
		{
			bool flag = callback == null;
			obj2 = 1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v53 @ X8_v8 (Il2CppClass<System.Delegate[]>)+40]
				obj2 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				// not recovered: Unmanaged memory load: [v53 @ X8_v8 (Il2CppClass<System.Delegate[]>)+40]
				obj3 = 0;
				if (flag2)
				{
					goto IL_0138;
				}
			}
			if (array.Length != 0)
			{
				// not recovered: Unmanaged memory load: [3CDE0D0]
				object key = 0;
				object obj4 = array + 32;
				obj4 = callback;
				// not recovered: Method not found @1833880
				Helper.AddStaticCallback((string)key, array);
				LogMessageFuncInternal callback2 = LogMessageFuncInternalImplementation.Delegate;
				return Bindings.EOS_Logging_SetCallback(callback2);
			}
		}
		else
		{
			NullReferenceException ex2 = new NullReferenceException();
			obj2 = 1;
		}
		ex = new IndexOutOfRangeException();
		obj3 = obj2;
		goto IL_0138;
		IL_0138:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		return (Result)ex3;
	}

	[Token(Token = "0x600114C")]
	[Address(RVA = "0x1B83E6C", Offset = "0x1B7FE6C", Length = "0x8")]
	public static Result SetLogLevel(LogCategory logCategory, LogLevel logLevel)
	{
		return Bindings.EOS_Logging_SetLogLevel(logCategory, logLevel);
	}

	[Token(Token = "0x600114D")]
	[Address(RVA = "0x1B83E74", Offset = "0x1B7FE74", Length = "0x8")]
	public LoggingInterface()
	{
	}
}
