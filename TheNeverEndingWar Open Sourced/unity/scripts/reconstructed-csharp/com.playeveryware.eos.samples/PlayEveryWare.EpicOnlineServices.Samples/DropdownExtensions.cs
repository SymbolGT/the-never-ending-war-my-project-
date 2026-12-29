using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000CD")]
public static class DropdownExtensions
{
	[Token(Token = "0x6000562")]
	[Address(RVA = "0x1E653F0", Offset = "0x1E613F0", Length = "0x1EC")]
	public unsafe static bool TryGetSelectedEnum<T>(this Dropdown dropdown, out T selected) where T : struct
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v23 @ SYSREG+28]
		_ = 0;
		nint num = 0;
		// not recovered: Unmanaged memory load: [v58 @ X8_v4 (Il2CppClass<T>)+F4]
		object obj3 = (nint)0 + (nint)15;
		object obj4 = obj3 & 0x1FFFFFFF0L;
		object obj6 = default;
		object obj5 = (ref *(byte*)(&obj6)) - (ref *(byte*)obj4);
		object obj7 = (ref *(byte*)(&obj6)) - (ref *(byte*)obj4);
		// not recovered: Method not found @3AE3E90
		bool flag = (object)dropdown == null;
		// not recovered: Unmanaged memory load: [v58 @ X8_v4 (Il2CppClass<T>)+F4]
		object obj8 = 0;
		int num2 = 0;
		List<Dropdown.OptionData> list = default;
		if (!flag)
		{
			list = dropdown.options;
			bool flag2 = list == null;
			// not recovered: Unmanaged memory load: [v58 @ X8_v4 (Il2CppClass<T>)+F4]
			obj8 = 0;
			num2 = 0;
			if (!flag2)
			{
				num2 = dropdown.m_Value;
				System.__Canon _Canon = ((List<System.__Canon>)(object)list)[dropdown.m_Value];
				bool flag3 = _Canon == null;
				obj8 = 0;
				list = (List<Dropdown.OptionData>)(object)_Canon;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [3CE5CF8]
					object obj9 = 0;
					// not recovered: Unmanaged memory load: [3CE11E0]
					object obj10 = 0;
					// not recovered: Unmanaged memory load: [v88 @ X0_v10 (System.__Canon)+10]
					string message = (string)obj9 + (string)0 + (string)obj10;
					Debug.Log(message);
					nint num3 = 0;
					// not recovered: Indirect call: [v213 @ X2_v6 (Il2CppMethodInfo)] (should have been resolved before IL gen)
					object obj12 = default;
					object obj11 = obj12 & 1;
					if (obj11 != null)
					{
						// not recovered: Method not found @3AE3D60
						// not recovered: Method not found @3AE3D60
						// not recovered: Method not found @1833884
						obj8 = obj5;
						num2 = (int)System.Runtime.CompilerServices.Unsafe.AsPointer(ref selected);
					}
					else
					{
						// not recovered: Method not found @3AE3E90
						// not recovered: Unmanaged memory load: [v58 @ X8_v4 (Il2CppClass<T>)+F4]
						obj8 = 0;
						num2 = 0;
					}
					// not recovered: Unmanaged memory load: [v23 @ SYSREG+28]
					nint num4 = 0;
					// not recovered: Unmanaged memory load: [v20 @ X29_v1-8]
					if (num4 == 0)
					{
						return (byte)(obj12 & 1) != 0;
					}
					goto IL_0230;
				}
			}
		}
		// not recovered: Unmanaged memory load: [v23 @ SYSREG+28]
		nint num5 = 0;
		// not recovered: Unmanaged memory load: [v20 @ X29_v1-8]
		bool flag4 = num5 != 0;
		NullReferenceException ex = (NullReferenceException)(object)list;
		if (!flag4)
		{
			ex = new NullReferenceException();
		}
		goto IL_0230;
		IL_0230:
		// not recovered: Method not found @3AE3E30
		bool result = default;
		return result;
	}

	[Token(Token = "0x6000563")]
	[Address(RVA = "0x1E65318", Offset = "0x1E61318", Length = "0xD8")]
	public unsafe static T GetSelectedEnum<T>(this Dropdown dropdown) where T : struct
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		_ = 0;
		// not recovered: Unmanaged memory load: [v26 @ X2+38]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v26 @ X2+38]
		bool flag = (nint)0 == 0;
		object obj4 = !flag;
		if (obj4 == null)
		{
			throw new ArgumentNullException();
		}
		// not recovered: Unmanaged memory load: [v47 @ X24_v2+8]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v49 @ X8_v2+F4]
		object obj6 = (nint)0 + (nint)15;
		object obj7 = obj6 & 0x1FFFFFFF0L;
		object obj9 = default;
		object obj8 = (ref *(byte*)(&obj9)) - (ref *(byte*)obj7);
		// not recovered: Method not found @3AE3E90
		object obj10 = obj3;
		// not recovered: Indirect call: [v61 @ X2_v2] (should have been resolved before IL gen)
		object obj12 = default;
		object obj11 = obj12 & 1;
		if (obj11 != null)
		{
			// not recovered: Method not found @3AE3D60
			object obj13 = obj8;
			// not recovered: Unmanaged memory load: [v49 @ X8_v2+F4]
			object obj14 = 0;
		}
		else
		{
			// not recovered: Method not found @3AE3E90
			object obj13 = 0;
			// not recovered: Unmanaged memory load: [v49 @ X8_v2+F4]
			object obj14 = 0;
		}
		// not recovered: Unmanaged memory load: [v19 @ SYSREG+28]
		nint num = 0;
		// not recovered: Unmanaged memory load: [v16 @ X29_v1-8]
		T result = default;
		if (num == 0)
		{
			return result;
		}
		// not recovered: Method not found @3AE3E30
		T result2 = default;
		return result2;
	}
}
