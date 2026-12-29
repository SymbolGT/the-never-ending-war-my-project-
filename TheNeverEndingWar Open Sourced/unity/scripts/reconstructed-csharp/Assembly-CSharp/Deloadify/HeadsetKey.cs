using System;
using System.Threading.Tasks;

namespace Deloadify;

[Token(Token = "0x200027C")]
internal static class HeadsetKey
{
	[Token(Token = "0x6001378")]
	[Address(RVA = "0x1A7B13C", Offset = "0x1A7713C", Length = "0xD0")]
	public static Task<string> Get()
	{
		// not recovered: Unmanaged memory load: [3CD4F50]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v38 @ X19_v2+38]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v38 @ X19_v2+38]
		bool flag = (nint)0 == 0;
		object obj4 = !flag;
		if (obj4 == null)
		{
			throw new ArgumentNullException();
		}
		object obj5 = obj3;
		// not recovered: Unmanaged memory load: [v60 @ X0_v4+98]
		object _ = 0;
		// not recovered: Unmanaged memory load: [3CD8D88]
		object _2 = 0;
		// not recovered: Unmanaged memory load: [3CD4FB0]
		object _3 = 0;
		return Plugin.Run((string)_2, (string)_3, (object[])_);
	}

	[Token(Token = "0x6001379")]
	[Address(RVA = "0x1A7D5C0", Offset = "0x1A795C0", Length = "0xF8")]
	public static Task<string> Sign(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object[] array = default;
		object obj2;
		IndexOutOfRangeException ex = default;
		object obj3;
		if (array != null)
		{
			bool flag = _1 == null;
			obj2 = 1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v58 @ X8_v8 (Il2CppClass<System.Object[]>)+40]
				obj2 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				// not recovered: Unmanaged memory load: [v58 @ X8_v8 (Il2CppClass<System.Object[]>)+40]
				obj3 = 0;
				if (flag2)
				{
					goto IL_0135;
				}
			}
			if (array.Length != 0)
			{
				// not recovered: Unmanaged memory load: [3CD8D88]
				object _2 = 0;
				// not recovered: Unmanaged memory load: [3CD8E68]
				object _3 = 0;
				object obj4 = array + 32;
				obj4 = _1;
				// not recovered: Method not found @1833880
				return Plugin.Run((string)_2, (string)_3, array);
			}
		}
		else
		{
			NullReferenceException ex2 = new NullReferenceException();
			obj2 = 1;
		}
		ex = new IndexOutOfRangeException();
		obj3 = obj2;
		goto IL_0135;
		IL_0135:
		// not recovered: Method not found @1833D8C
		return (Task<string>)(object)new ArgumentNullException();
	}
}
