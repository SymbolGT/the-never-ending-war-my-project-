using System;
using System.Collections.Generic;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000038")]
public class LogLevelConfig : Config
{
	[Token(Token = "0x4000085")]
	[FieldOffset(Offset = "0x38")]
	public List<LogCategoryLevelPair> LogCategoryLevelPairs;

	[Token(Token = "0x60000C4")]
	[Address(RVA = "0x1BD8F8C", Offset = "0x1BD4F8C", Length = "0xEC")]
	static LogLevelConfig()
	{
		// not recovered: Unmanaged memory load: [3CE1288]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CE1298]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE12A0]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v58 @ X0_v3+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CE1290]
		object obj6 = 0;
		Func<System.__Canon> func = new Func<System.__Canon>(obj5, (IntPtr)obj4);
		// not recovered: Method not found @1E4C6BC
	}

	[Token(Token = "0x60000C5")]
	[Address(RVA = "0x1BD9078", Offset = "0x1BD5078", Length = "0x70")]
	protected LogLevelConfig()
	{
		// not recovered: Unmanaged memory load: [3CE12A8]
		object filename = 0;
		base._002Ector((string)filename);
	}
}
