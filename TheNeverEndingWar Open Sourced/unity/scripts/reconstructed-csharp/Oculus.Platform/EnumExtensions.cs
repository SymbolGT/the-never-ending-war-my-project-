using System;
using System.Reflection;

[Token(Token = "0x200000C")]
public static class EnumExtensions
{
	[Token(Token = "0x6000025")]
	[Address(RVA = "0x2F5F960", Offset = "0x2F5B960", Length = "0x130")]
	public static string GetDescription(this Enum value)
	{
		// not recovered: Method not found @1833738
		Enum obj = default;
		nint num = (nint)obj;
		// not recovered: Indirect call: [v65 @ X8_v6 (Il2CppClass<System.Enum>)+160] (should have been resolved before IL gen)
		Type type = default;
		string name = default;
		FieldInfo field = type.GetField(name);
		object obj6;
		object obj7;
		if (field != null)
		{
			// not recovered: Unmanaged memory load: [3CE7F58]
			object obj2 = 0;
			Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj2);
			nint num2 = (nint)field;
			// not recovered: Indirect call: [v148 @ X8_v14 (Il2CppClass<System.Reflection.FieldInfo>)+210] (should have been resolved before IL gen)
			object obj3 = default;
			if (obj3 != null)
			{
				// not recovered: Unmanaged memory load: [3CE7F50]
				object obj4 = 0;
				// not recovered: Method not found @1833984
				object obj5 = default;
				if (obj5 != null)
				{
					// not recovered: Unmanaged memory load: [v80 @ X0_v25+18]
					if ((nint)0 == 0)
					{
						goto IL_0180;
					}
					// not recovered: Unmanaged memory load: [v80 @ X0_v25+18]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v80 @ X0_v25+20]
						obj = (Enum)0;
						nint num3 = (nint)obj;
						// not recovered: Unmanaged memory load: [v160 @ X8_v18 (Il2CppClass<System.Enum>)+1A0]
						obj6 = 0;
						// not recovered: Unmanaged memory load: [v160 @ X8_v18 (Il2CppClass<System.Enum>)+1A8]
						obj7 = 0;
						goto IL_01c9;
					}
				}
				else
				{
					InvalidCastException ex = new InvalidCastException();
				}
				return (string)(object)new IndexOutOfRangeException();
			}
		}
		goto IL_0180;
		IL_0180:
		nint num4 = (nint)obj;
		// not recovered: Unmanaged memory load: [v150 @ X8_v9 (Il2CppClass<System.Enum>)+160]
		obj6 = 0;
		// not recovered: Unmanaged memory load: [v150 @ X8_v9 (Il2CppClass<System.Enum>)+168]
		obj7 = 0;
		goto IL_01c9;
		IL_01c9:
		// not recovered: Indirect jump: v115 @ X2_v6 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}
}
